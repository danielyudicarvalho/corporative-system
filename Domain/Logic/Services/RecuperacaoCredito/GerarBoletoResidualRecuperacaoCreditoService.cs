namespace Domain.Logic.Services.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Entities.RecuperacaoCredito;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.RecuperacaoCredito;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    public class GerarBoletoResidualRecuperacaoCreditoService : BaseRecuperacaoCreditoService, IGerarBoletoResidualRecuperacaoCreditoService
    {
        private readonly IFeriadoRepository feriadoRepository;
        private readonly IBoletoService boletoService;

        public GerarBoletoResidualRecuperacaoCreditoService(IRecuperacaoCreditoRepository repository, IFeriadoRepository feriadoRepository, IBoletoService boletoService) : base(repository)
        {
            this.feriadoRepository = feriadoRepository;
            this.boletoService = boletoService;
        }

        public RecuperacaoCredito GerarBoletoResidual(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.VerificaSePodeGerarBoletoResidual();
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            using (var transacao = new TransactionScope())
            {
                recuperacaoCredito.SubstituirGuiasGerandoNovasGuiasParaGeracaoDeBoletoResidual(usuarioLogado.UsuarioID);
                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                var boletoResidual = GerarBoleto(recuperacaoCredito, usuarioLogado);
                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                recuperacaoCredito.GerarParcelaBoletoResidualCancelandoParcelasSemPagamento(boletoResidual, usuarioLogado.UsuarioID);
                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                if (_repository.Atualizar(recuperacaoCredito))
                {
                    recuperacaoCredito.AdicionarMensagemDeSucesso("Boleto residual gerado com sucesso!");
                    transacao.Complete();
                }
                else
                    recuperacaoCredito.AdicionarQuebraDeRegra("Não foi possível gerar o boleto residual!");
            }
            return recuperacaoCredito;
        }

        public RecuperacaoCredito Gerar2ViaBoletoResidual(int recuperacaoCreditoID, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.VerificaSePodeGerarSegundaViaBoletoResidual();
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            var boletoAtual = recuperacaoCredito.ObterBoletoResidual();

            if (boletoAtual == null)
            {
                recuperacaoCredito.AdicionarQuebraDeRegra("Boleto não encontrado!");
                return recuperacaoCredito;
            }

            if (boletoAtual.EhDeAnuidade())
            {
                boletoAtual.Guias.First().Titulo.VerificaSePodeGerar2ViaBoletoAnuidadeParcelada();
                if (!boletoAtual.Guias.First().Titulo.EhValido)
                {
                    boletoAtual.AdicionarQuebrasDeRegra(boletoAtual.Guias.First().Titulo.ObterMensagens());
                }
            }
            else
                boletoAtual.VerificaSePodeGerarSegundaVia(dataVencimento);

            if (!boletoAtual.EhValido)
            {
                recuperacaoCredito.AdicionarQuebrasDeRegra(boletoAtual.ObterMensagens());
                return recuperacaoCredito;
            }

            var novasGuias = boletoAtual.CopiarGuiasParaGerar2Via(usuarioLogado.UsuarioID);

            using (var ts = new TransactionScope())
            {
                if (!GerarBoleto2Via(usuarioLogado, novasGuias, boletoAtual, recuperacaoCredito, out var novoBoleto)) return recuperacaoCredito;

                recuperacaoCredito.Informar2ViaBoleto(dataVencimento, novoBoleto, usuarioLogado.UsuarioID);
                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                if (_repository.Atualizar(recuperacaoCredito))
                {
                    recuperacaoCredito.AdicionarMensagem($"2ª via do boleto {boletoAtual.NossoNumero} gerada com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                {
                    recuperacaoCredito.AdicionarQuebraDeRegra($"Não foi possível gerar a 2ª via do boleto {boletoAtual.NossoNumero}!");
                    ts.Dispose();
                }
            }

            return recuperacaoCredito;
        }

        private bool GerarBoleto2Via(UsuarioLogado usuarioLogado, List<Guia> novasGuias, Boleto boletoAtual, RecuperacaoCredito recuperacaoCredito, out Boleto novoBoleto)
        {
            novoBoleto = boletoService.GerarBoletoBloqueandoSegundaViaManutencao(novasGuias, boletoAtual.PagadorPessoa, boletoAtual.Mensagem, boletoAtual.ObterMensagemCriterioParaGerar2Via(), usuarioLogado);

            if (novoBoleto.EhValido) return novoBoleto.EhValido;

            recuperacaoCredito.AdicionarQuebrasDeRegra(novoBoleto.ObterMensagens());

            return novoBoleto.EhValido;
        }

        private Boleto GerarBoleto(RecuperacaoCredito recuperacaoCredito, UsuarioLogado usuarioLogado)
        {
            var novasGuias = recuperacaoCredito.Titulo.GuiasAtivas.Where(g => g.GuiaSubstituidaID.HasValue && g.GuiaID == 0).ToList();
            var dataVencimento = feriadoRepository.ObterDiaUtilMaisProximo(novasGuias.First().DataVencimento);
            var mensagemParcelasBoleto = novasGuias.GroupBy(g => g.NumeroParcela).Count() > 1 ? $" das parcelas {string.Join(",", novasGuias.GroupBy(g => g.NumeroParcela).Select(g => g.Key))}" : $" da parcela {novasGuias.First().NumeroParcela}";
            var tipoCriterioCobranca = (ETipoCriterioCobranca)novasGuias.First(g => !g.AcrescimoDecrescimoID.HasValue).CriterioCobranca.TipoCriterioCobrancaID;
            var mensagem = $"{tipoCriterioCobranca.Descricao()}{new Boleto().ObterMensagemBoletoParaGerarTituloFinanceiroRecuperacaoCredito(recuperacaoCredito)}{mensagemParcelasBoleto}";

            novasGuias.ForEach(guia => guia.NumeroParcela = recuperacaoCredito.Parcelas.Max(p => p.NumeroParcela) + 1);

            var boleto = boletoService.GerarBoletoBloqueandoImpressaoManutencao(novasGuias, recuperacaoCredito.Pessoa, dataVencimento, mensagem, null, usuarioLogado);
            if (boleto.EhValido) return boleto;

            recuperacaoCredito.EhValido = false;
            recuperacaoCredito.AdicionarMensagens(boleto.ObterMensagens());
            return null;
        }
    }
}