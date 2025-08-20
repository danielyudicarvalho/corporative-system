namespace Domain.Logic.Services.Financeiro.DividaAtiva.Administrativa.Cobranca
{
    using Commons.Util;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.MemoriaCalculo;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.DividaAtiva.Administrativa.Cobranca;
    using Services.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using  static System.DateTime;
    public class Gerar2ViaBoletoDividaAtivaAdmService : BaseDividaAtivaService, IGerar2ViaBoletoDividaAtivaAdmService
    {
        private readonly IBoletoService _boletoService;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;

        public Gerar2ViaBoletoDividaAtivaAdmService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService, IBoletoService boletoService, ICriterioCobrancaRepository criterioCobrancaRepository) : base(repository, dividaAtivaMemoriaCalculoService)
        {
            _boletoService = boletoService;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
        }

        public DividaAtiva Gerar(int dividaAtivaID, int boletoID, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeGerar2ViaDeBoleto();
            if (!dividaAtiva.EhValido) return dividaAtiva;

            var boletoAtual = dividaAtiva.ObterBoletoPorBoletoID(boletoID);
            if (boletoAtual == null)
            {
                dividaAtiva.AdicionarQuebraDeRegra("Boleto não encontrado!");
                return dividaAtiva;
            }

            boletoAtual.VerificaSePodeGerarSegundaVia();

            if (!boletoAtual.EhValido)
            {
                dividaAtiva.AdicionarMensagens(boletoAtual.ObterMensagens());
                dividaAtiva.EhValido = false;
                return dividaAtiva;
            }

            if (!GerarMemoriaDeCalculo(usuarioLogado, boletoAtual, dividaAtiva, out var memoriaCalculo)) return dividaAtiva;

            var novasGuias = boletoAtual.CopiarGuiasParaGerar2Via(usuarioLogado.UsuarioID);
            if (!GerarGuiasDeAcrescimo(usuarioLogado, memoriaCalculo, novasGuias, dividaAtiva)) return dividaAtiva;

            using (var ts = new TransactionScope())
            {
                if (!GerarBoleto(dataVencimento, usuarioLogado, novasGuias, boletoAtual, dividaAtiva, out var novoBoleto)) return dividaAtiva;

                if (novoBoleto.Valor < boletoAtual.Valor)
                {
                    dividaAtiva.AdicionarQuebraDeRegra($"O valor da 2ª via {novoBoleto.Valor:C} não pode ser menor que {boletoAtual.Valor:C}!");
                    return dividaAtiva;
                }

                dividaAtiva.InformarMemoriaCalculoE2ViaBoleto(memoriaCalculo, novoBoleto, usuarioLogado.UsuarioID);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                boletoAtual.Substituir(novoBoleto, usuarioLogado.UsuarioID);
                if (boletoAtual.EhValido && Repository.Atualizar(dividaAtiva))
                {
                    dividaAtiva.AdicionarMensagem($"2ª via do boleto {boletoAtual.NossoNumero} gerada com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                {
                    dividaAtiva.AdicionarQuebraDeRegra($"Não foi possível gerar a 2ª via do boleto {boletoAtual.NossoNumero}!");
                    ts.Dispose();
                }
            }

            return dividaAtiva;
        }

        private bool GerarMemoriaDeCalculo(UsuarioLogado usuarioLogado, Boleto boletoAtual, DividaAtiva dividaAtiva, out DividaAtivaMemoriaCalculo memoriaCalculo)
        {
            memoriaCalculo = DividaAtivaMemoriaCalculoService.GerarMemoriaCalculoPara2Via(boletoAtual.Valor,
                boletoAtual.ObterDataVencimentoGuiaAtiva(), DateTime.Today,
                boletoAtual.ObterPrincipalCriterioCobrancaID(), usuarioLogado);

            if (!memoriaCalculo.EhValido)
            {
                dividaAtiva.AdicionarMensagens(memoriaCalculo.ObterMensagens());
                dividaAtiva.EhValido = false;
            }

            return memoriaCalculo.EhValido;
        }
        private bool GerarBoleto(DateTime dataVencimento, UsuarioLogado usuarioLogado, List<Guia> novasGuias, Boleto boletoAtual, DividaAtiva dividaAtiva, out Boleto novoBoleto)
        {
            novoBoleto = _boletoService.GerarBoletoBloqueandoSegundaViaManutencao(novasGuias, boletoAtual.PagadorPessoa, dataVencimento, boletoAtual.Mensagem, boletoAtual.ObterMensagemCriterioParaGerar2Via(), usuarioLogado);

            if (!novoBoleto.EhValido)
            {
                dividaAtiva.AdicionarMensagens(novoBoleto.ObterMensagens());
                dividaAtiva.EhValido = false;
            }

            return novoBoleto.EhValido;
        }
        private bool GerarGuiasDeAcrescimo(UsuarioLogado usuarioLogado, DividaAtivaMemoriaCalculo memoriaCalculo, List<Guia> novasGuias, DividaAtiva dividaAtiva)
        {

            foreach (var guia in novasGuias.Where(x => x.CriterioCobranca.AnoReferencia < Today.Year))
            {
                guia.CriterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(guia.CriterioCobranca.ETipoCriterioCobranca, Today.Year);
                guia.CriterioCobrancaID = guia.CriterioCobranca?.TipoCriterioCobrancaID ?? 0;
            }


            foreach (var acrescimo in memoriaCalculo.Acrescimos)
            {
                var novaGuia = GerarNovaGuiaAcrescimo(usuarioLogado.UsuarioID, novasGuias, acrescimo.AcrescimoDecrescimo.AcrescimoDecrescimoValorID, acrescimo.Valor);
                if (!novaGuia.EstadoValidoSegundaViaGuia())
                {
                    dividaAtiva.AdicionarMensagens(novaGuia.ObterMensagens());
                    dividaAtiva.EhValido = false;
                    return false;
                }

                novasGuias.Add(novaGuia);
            }

            return true;
        }
        private Guia GerarNovaGuiaAcrescimo(int usuarioID, List<Guia> novasGuias, EAcrescimoDecrescimo acrescimoValorID, decimal valor)
        {
            var novaGuia = new Guia();
            var acrescimoDecrescimo = novasGuias.FirstOrDefault(g => g.CriterioCobranca.AcrescimosDecrescimos.Any(ac => ac.AcrescimoDecrescimoValorID == acrescimoValorID))
                ?.CriterioCobranca.AcrescimosDecrescimos.FirstOrDefault(ac => ac.AcrescimoDecrescimoValorID == acrescimoValorID);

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