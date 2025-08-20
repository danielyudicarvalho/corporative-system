namespace Domain.Logic.Services.Financeiro.DividaAtiva.Executiva
{
    using System;
    using System.Collections.Generic;
    using System.Transactions;
    using System.Linq;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Executiva;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using Entities.Financeiro.Boleto;
    using static System.DateTime;
    public class Gerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService : BaseService<DividaAtivaCobrancaExecucaoFiscal>, IGerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService
    {
        protected readonly IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService;
        private readonly IDividaAtivaCobrancaExecucaoFiscalRepository repository;
        private readonly IBoletoService boletoService;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;
        public Gerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService(IDividaAtivaCobrancaExecucaoFiscalRepository repository, IBoletoService boletoService, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService, ICriterioCobrancaRepository criterioCobrancaRepository) : base(repository)
        {
            this.repository = repository;
            this.boletoService = boletoService;
            this.dividaAtivaMemoriaCalculoService = dividaAtivaMemoriaCalculoService;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
        }
        public DividaAtivaCobrancaExecucaoFiscal Gerar2Via(int dividaAtivaCobrancaExecucaoFiscalID, int boletoID, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var dividaExecucaoFiscal = ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);

            if (!dividaExecucaoFiscal.EhValido) return dividaExecucaoFiscal;

            dividaExecucaoFiscal.VerificaSePodeGerar2ViaDeBoleto();
            if (!dividaExecucaoFiscal.EhValido) return dividaExecucaoFiscal;

            var boletoAtual = dividaExecucaoFiscal.ObterBoletoPorBoletoID(boletoID);
            if (boletoAtual == null)
            {
                dividaExecucaoFiscal.AdicionarQuebraDeRegra("Boleto não encontrado!");
                return dividaExecucaoFiscal;
            }

            boletoAtual.VerificaSePodeGerarSegundaVia();

            if (!boletoAtual.EhValido)
            {
                dividaExecucaoFiscal.AdicionarMensagens(boletoAtual.ObterMensagens());
                dividaExecucaoFiscal.EhValido = false;
                return dividaExecucaoFiscal;
            }

            if (boletoAtual.Guias.Any(x=>x.Titulo.TipoCriterioCobrancaID == (int) dividaExecucaoFiscal.ObterTipoCriterioCobrancaHonorariosSucumbencia()))
            {
                var novoBoleto = boletoService.GerarSegundaVia(dataVencimento, boletoAtual.BoletoID, usuarioLogado);
                dividaExecucaoFiscal.EhValido = novoBoleto.EhValido;
                dividaExecucaoFiscal.AdicionarMensagens(novoBoleto.ObterMensagens());
                return dividaExecucaoFiscal;
            }

            if (!GerarMemoriaDeCalculo(usuarioLogado, boletoAtual, dividaExecucaoFiscal, out var memoriaCalculo)) return dividaExecucaoFiscal;

            var novasGuias = boletoAtual.CopiarGuiasParaGerar2Via(usuarioLogado.UsuarioID);
            if (!GerarGuiasDeAcrescimo(usuarioLogado, memoriaCalculo, novasGuias, dividaExecucaoFiscal)) return dividaExecucaoFiscal;

            using (var ts = new TransactionScope())
            {
                if (!GerarBoleto(dataVencimento, usuarioLogado, novasGuias, boletoAtual, dividaExecucaoFiscal, out var novoBoleto)) return dividaExecucaoFiscal;

                dividaExecucaoFiscal.InformarMemoriaCalculoE2ViaBoleto(memoriaCalculo, novoBoleto, usuarioLogado.UsuarioID);
                if (!dividaExecucaoFiscal.EhValido) return dividaExecucaoFiscal;

                boletoAtual.Substituir(novoBoleto, usuarioLogado.UsuarioID);
                if (boletoAtual.EhValido && repository.Atualizar(dividaExecucaoFiscal))
                {
                    dividaExecucaoFiscal.AdicionarMensagem($"2ª via do boleto {boletoAtual.NossoNumero} gerada com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                {
                    dividaExecucaoFiscal.AdicionarQuebraDeRegra($"Não foi possível gerar a 2ª via do boleto {boletoAtual.NossoNumero}!");
                    ts.Dispose();
                }
            }

            return dividaExecucaoFiscal;
        }

        private bool GerarMemoriaDeCalculo(UsuarioLogado usuarioLogado, Boleto boletoAtual, DividaAtivaCobrancaExecucaoFiscal dividaAtiva, out DividaAtivaMemoriaCalculo memoriaCalculo)
        {
            memoriaCalculo = dividaAtivaMemoriaCalculoService.GerarMemoriaCalculoPara2Via(boletoAtual.Valor,
                boletoAtual.ObterDataVencimentoGuiaAtiva(), DateTime.Today,
                boletoAtual.ObterPrincipalCriterioCobrancaID(), usuarioLogado);

            if (!memoriaCalculo.EhValido)
            {
                dividaAtiva.AdicionarMensagens(memoriaCalculo.ObterMensagens());
                dividaAtiva.EhValido = false;
            }

            return memoriaCalculo.EhValido;
        }
        private bool GerarBoleto(DateTime dataVencimento, UsuarioLogado usuarioLogado, List<Guia> novasGuias, Boleto boletoAtual, DividaAtivaCobrancaExecucaoFiscal dividaAtiva, out Boleto novoBoleto)
        {
            novoBoleto = boletoService.GerarBoletoBloqueandoSegundaViaManutencao(novasGuias, boletoAtual.PagadorPessoa, dataVencimento, boletoAtual.Mensagem, boletoAtual.ObterMensagemCriterioParaGerar2Via(), usuarioLogado);

            if (!novoBoleto.EhValido)
            {
                dividaAtiva.AdicionarMensagens(novoBoleto.ObterMensagens());
                dividaAtiva.EhValido = false;
            }

            return novoBoleto.EhValido;
        }
        private bool GerarGuiasDeAcrescimo(UsuarioLogado usuarioLogado, DividaAtivaMemoriaCalculo memoriaCalculo, List<Guia> novasGuias, DividaAtivaCobrancaExecucaoFiscal dividaAtiva)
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
        private DividaAtivaCobrancaExecucaoFiscal ObterPorID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            var dividaAtivaCobrancaExecucaoFiscal = _repository.ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);
            if (dividaAtivaCobrancaExecucaoFiscal != null) return dividaAtivaCobrancaExecucaoFiscal;

            dividaAtivaCobrancaExecucaoFiscal = new DividaAtivaCobrancaExecucaoFiscal();
            dividaAtivaCobrancaExecucaoFiscal.AdicionarQuebraDeRegra("Não foi possível localizar o processo de execução fiscal!");
            return dividaAtivaCobrancaExecucaoFiscal;
        }

    }
}
