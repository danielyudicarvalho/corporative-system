namespace Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.MemoriaCalculo;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public partial class Gerar2ViaBoletoDividaAtivaTermoConfissaoService : BaseService<DividaAtivaTermoConfissao>, IGerar2ViaBoletoDividaAtivaTermoConfissaoService
    {
        private readonly IDividaAtivaTermoConfissaoRepository repository;
        private readonly IDividaAtivaMemoriaCalculoService memoriaCalculoService;
        private readonly IBoletoService boletoService;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;

        public Gerar2ViaBoletoDividaAtivaTermoConfissaoService(IDividaAtivaTermoConfissaoRepository repository, IDividaAtivaMemoriaCalculoService memoriaCalculoService, IBoletoService boletoService, ICriterioCobrancaRepository criterioCobrancaRepository) : base(repository)
        {
            this.repository = repository;
            this.memoriaCalculoService = memoriaCalculoService;
            this.boletoService = boletoService;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
        }

        public DividaAtivaTermoConfissao Gerar(int dividaAtivaTermoConfissaoID, int numeroParcela, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var termoConfissao = ObterValidarTermoConfissao(dividaAtivaTermoConfissaoID);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.VerificaSePodeGerarSegundaViaBoleto(numeroParcela);

            if (!termoConfissao.EhValido) return termoConfissao;

            var parcelaAtual = termoConfissao.ObterParcelaAtivaPorNumero(numeroParcela);
            if (!GerarMemoriaDeCalculo(parcelaAtual, termoConfissao, out var memoriaCalculo, usuarioLogado)) return termoConfissao;

            var novasGuias = parcelaAtual.CopiarGuiasParaGerar2Via(usuarioLogado.UsuarioID);
            if (!GerarGuiasDeAcrescimo(memoriaCalculo, novasGuias, termoConfissao, usuarioLogado)) return termoConfissao;

            using (var transacao = new TransactionScope())
            {
                if (!GerarBoleto(dataVencimento, novasGuias, parcelaAtual, termoConfissao, out var novoBoleto, usuarioLogado)) return termoConfissao;

                termoConfissao.InformarMemoriaCalculoE2ViaBoleto(memoriaCalculo, numeroParcela, novoBoleto, usuarioLogado.UsuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;

                if (repository.Atualizar(termoConfissao))
                {
                    termoConfissao.AdicionarMensagem($"2ª via do boleto {novoBoleto.NossoNumero} gerada com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                    termoConfissao.AdicionarQuebraDeRegra("Não foi possível gerar a 2ª via!");
            }

            return termoConfissao;
        }
        private DividaAtivaTermoConfissao ObterValidarTermoConfissao(int dividaAtivaTermoConfissaoID)
        {
            var termo = repository.ObterPorID(dividaAtivaTermoConfissaoID);

            if (termo == null)
            {
                termo = new DividaAtivaTermoConfissao();
                termo.AdicionarQuebraDeRegra("Não foi possível obter o Termo de confissão!");
            }

            return termo;
        }
        private bool GerarMemoriaDeCalculo(DividaAtivaTermoConfissaoParcela parcelaAtual, DividaAtivaTermoConfissao termoConfissao, out DividaAtivaMemoriaCalculo memoriaCalculo, UsuarioLogado usuarioLogado)
        {
            memoriaCalculo = memoriaCalculoService.GerarMemoriaCalculoPara2Via(parcelaAtual.Valor, parcelaAtual.DataVencimento, Today, parcelaAtual.ObterPrincipalCriterioCobrancaID(), usuarioLogado);
            if (memoriaCalculo.EhValido) return true;

            termoConfissao.AdicionarMensagens(memoriaCalculo.ObterMensagens());
            termoConfissao.EhValido = false;

            return memoriaCalculo.EhValido;
        }
        private bool GerarBoleto(DateTime dataVencimento, List<Guia> novasGuias, DividaAtivaTermoConfissaoParcela parcelaAtual, DividaAtivaTermoConfissao termoConfissao, out Boleto novoBoleto, UsuarioLogado usuarioLogado)
        {
            novoBoleto = boletoService.GerarBoletoBloqueandoSegundaViaManutencao(novasGuias, termoConfissao.PessoaInteressado, dataVencimento, $"TC. Nº{termoConfissao.Numero} Segunda Via parcela n. {parcelaAtual.Numero}", usuarioLogado);
            if (novoBoleto.EhValido) return true;

            termoConfissao.AdicionarMensagens(novoBoleto.ObterMensagens());
            termoConfissao.EhValido = false;

            return novoBoleto.EhValido;
        }
        private bool GerarGuiasDeAcrescimo(DividaAtivaMemoriaCalculo memoriaCalculo, List<Guia> novasGuias, DividaAtivaTermoConfissao termoConfissao, UsuarioLogado usuarioLogado)
        {
            foreach (var guia in novasGuias.Where(x => x.CriterioCobranca.AnoReferencia < Today.Year))
            {
                guia.CriterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(guia.CriterioCobranca.ETipoCriterioCobranca, Today.Year);
                guia.CriterioCobrancaID = guia.CriterioCobranca?.TipoCriterioCobrancaID ?? 0;
            }

            foreach (var acrescimo in memoriaCalculo.Acrescimos)
            {
                var novaGuia = GerarNovaGuiaAcrescimo(novasGuias, acrescimo.AcrescimoDecrescimo.AcrescimoDecrescimoValorID, acrescimo.Valor, usuarioLogado.UsuarioID);
                if (!novaGuia.EstadoValidoSegundaViaGuia())
                {
                    termoConfissao.AdicionarMensagens(novaGuia.ObterMensagens());
                    termoConfissao.EhValido = false;
                    return false;
                }

                novasGuias.Add(novaGuia);
            }

            return true;
        }
        private Guia GerarNovaGuiaAcrescimo(List<Guia> novasGuias, EAcrescimoDecrescimo acrescimoValorID, decimal valor, int usuarioID)
        {
            var novaGuia = new Guia();
            var acrescimoDecrescimo = novasGuias.FirstOrDefault(g => g.CriterioCobranca.AcrescimosDecrescimos.Any(ac => ac.AcrescimoDecrescimoValorID == acrescimoValorID))?.CriterioCobranca.AcrescimosDecrescimos.FirstOrDefault(ac => ac.AcrescimoDecrescimoValorID == acrescimoValorID);
            if (acrescimoDecrescimo == null)
            {
                novaGuia.AdicionarQuebraDeRegra($"Acrescimo {acrescimoValorID.Descricao()} não está configurado!");
                return novaGuia;
            }

            acrescimoDecrescimo.VerificaSePossuiCriterioENaturezaFinanceira();
            if (!acrescimoDecrescimo.EhValido)
            {
                novaGuia.EhValido = false;
                novaGuia.AdicionarMensagens(acrescimoDecrescimo.ObterMensagens());
                return novaGuia;
            }

            novaGuia = new Guia(usuarioID, valor, acrescimoDecrescimo.CriterioCobranca.AnoReferencia, acrescimoDecrescimo.Criterio, acrescimoDecrescimo.NaturezaFinanceira, acrescimoDecrescimo, novasGuias.First().DataVencimento, novasGuias.First().NumeroParcela, EFormaPagamento.Boleto_Bancário)
            {
                CriterioCobranca = acrescimoDecrescimo.Criterio,
                TituloID = novasGuias.First().Titulo.TituloID,
                Titulo = novasGuias.First().Titulo
            };
            return novaGuia;
        }

       
    }
}