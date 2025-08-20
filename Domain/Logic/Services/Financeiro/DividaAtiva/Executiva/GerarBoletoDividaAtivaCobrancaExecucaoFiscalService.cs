namespace Domain.Logic.Services.Financeiro.DividaAtiva.Executiva
{
    using System.Transactions;
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.Executiva;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.DividaAtiva.Executiva;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class GerarBoletoDividaAtivaCobrancaExecucaoFiscalService : BaseService<DividaAtivaCobrancaExecucaoFiscal>, IGerarBoletoDividaAtivaCobrancaExecucaoFiscalService
    {
        private readonly IDividaAtivaCobrancaExecucaoFiscalRepository repository;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;
        private readonly IFeriadoRepository feriadoRepository;
        private readonly IBoletoService boletoService;
        private const int NumeroParcela = 1;

        public GerarBoletoDividaAtivaCobrancaExecucaoFiscalService(IDividaAtivaCobrancaExecucaoFiscalRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IFeriadoRepository feriadoRepository, IBoletoService boletoService) : base(repository)
        {
            this.repository = repository;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
            this.feriadoRepository = feriadoRepository;
            this.boletoService = boletoService;
        }

        public DividaAtivaCobrancaExecucaoFiscal GerarBoleto(int dividaAtivaCobrancaExecucaoFiscalID, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var dividaExecucaoFiscal = ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);
            if (!dividaExecucaoFiscal.EhValido) return dividaExecucaoFiscal;

            dividaExecucaoFiscal.VerificaSePodeGerarBoleto();
            if (!dividaExecucaoFiscal.EhValido) return dividaExecucaoFiscal;

            var tituloProcesso = GerarTituloFinanceiroProcesso(dividaExecucaoFiscal,dataVencimento, usuarioLogado);
            if (!dividaExecucaoFiscal.EhValido) return dividaExecucaoFiscal;

            Titulo tituloHonorarios = null;

            if (!dividaExecucaoFiscal.PossuiPagamentoHonorariosSucumbencia())
            {
                tituloHonorarios = GerarTituloFinanceiroHonorariosDeSucumbencia(dividaExecucaoFiscal,dataVencimento, usuarioLogado);
                if (!dividaExecucaoFiscal.EhValido) return dividaExecucaoFiscal;
            }

            dividaExecucaoFiscal.AdicionarTituloFinanceiroNaCobranca(tituloProcesso, tituloHonorarios, usuarioLogado.UsuarioID);
            if (!dividaExecucaoFiscal.EhValido) return dividaExecucaoFiscal;

            if (repository.Atualizar(dividaExecucaoFiscal))
                dividaExecucaoFiscal.AdicionarMensagem("Boleto gerado com sucesso!", ETipoMensagem.SUCESSO);
            else
                dividaExecucaoFiscal.AdicionarQuebraDeRegra("Não foi possível gerar o boleto!");

            return dividaExecucaoFiscal;
        }

        public DividaAtivaCobrancaExecucaoFiscal GerarBoletoHonorariosSucumbencia(int dividaAtivaCobrancaExecucaoFiscalID, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var divida = ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);

            if (!divida.EhValido) return divida;

            divida.VerificaSePodeGerarTituloDeHonorarioSucumbencia();

            if (!divida.EhValido) return divida;

            using (var ts = new TransactionScope())
            {

                var titulo = GerarTituloFinanceiroHonorariosDeSucumbencia(divida,dataVencimento, usuarioLogado);

                if (!divida.EhValido) return divida;

                divida.AdicionarTituloHonorariosSucumbenciaNoControlePagamentoValido(titulo, usuarioLogado.UsuarioID);


                if (repository.Atualizar(divida))
                {
                    divida.AdicionarMensagem("Boleto de honorários de sucumbência gerado com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                {
                    divida.AdicionarQuebraDeRegra("Não foi possível gerar o boleto de honorários de sucumbência!");
                    ts.Dispose();
                }
            }

            return divida;
        }

        private Titulo GerarTituloFinanceiroProcesso(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var criterioCobranca = ObterCriterioCobranca(dividaAtiva, dividaAtiva.ObterTipoCriterioCobrancaExecutivo());
            if (!dividaAtiva.EhValido) return null;

            //var dataVencimento = feriadoRepository.ObterDiaUtilMaisProximo(Today.AddDays(criterioCobranca.QuantidadeDiasAVencer));
            var titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, dividaAtiva.ObterInteressado().PessoaID ?? 0, dividaAtiva.UltimaMemoriaCalculoPagamento.ValorAtualizadoSemDesconto, dataVencimento, usuarioLogado.UsuarioID);

            GerarGuiasAcrescimo(dividaAtiva, titulo, dataVencimento, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return null;

            GerarGuiaPrincipal(dividaAtiva, titulo, criterioCobranca, dataVencimento, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return null;

            GerarGuiaAcompanhamento(dividaAtiva, titulo, criterioCobranca, dataVencimento, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return null;

            GerarBoletoPrincipal(dividaAtiva, titulo, usuarioLogado);
            if (!dividaAtiva.EhValido) return null;

            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();
            if (dividaAtiva.EhValido) return titulo;

            dividaAtiva.AdicionarMensagens(titulo.ObterMensagens());
            dividaAtiva.EhValido = false;
            return null;
        }
        private Titulo GerarTituloFinanceiroHonorariosDeSucumbencia(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var criterioCobranca = ObterCriterioCobranca(dividaAtiva, dividaAtiva.ObterTipoCriterioCobrancaHonorariosSucumbencia());
            if (!dividaAtiva.EhValido) return null;

            //var dataVencimento = feriadoRepository.ObterDiaUtilMaisProximo(Today.AddDays(criterioCobranca.QuantidadeDiasAVencer));
            var titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, dividaAtiva.ObterInteressado().PessoaID ?? 0, dividaAtiva.UltimaMemoriaCalculoPagamento.ValorHonorarioSucumbencia, dataVencimento, usuarioLogado.UsuarioID);

            GerarGuiaHonorariosDeSucumbencia(dividaAtiva, criterioCobranca, titulo, dataVencimento, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return null;
            GerarBoletoHonorariosDeSucumbencia(dividaAtiva, titulo, usuarioLogado);

            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();
            if (dividaAtiva.EhValido) return titulo;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(titulo.ObterMensagens());
            return null;
        }
        private void GerarBoletoPrincipal(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, Titulo titulo, UsuarioLogado usuarioLogado)
        {
            GerarBoleto(dividaAtiva, titulo.Guias, dividaAtiva.ObterTipoCriterioCobrancaExecutivo().Descricao(), usuarioLogado);
        }
        private void GerarGuiasAcrescimo(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, Titulo titulo, DateTime dataVencimento, int usuarioID)
        {
            foreach (var memoriaCalculoAcrescimo in dividaAtiva.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.AcrescimosSemDesconto)
            {
                var guiaAcrescimoDecrescimo = new Guia(usuarioID, memoriaCalculoAcrescimo.Valor, memoriaCalculoAcrescimo.AcrescimoDecrescimo.Criterio.AnoReferencia, memoriaCalculoAcrescimo.AcrescimoDecrescimo.Criterio, memoriaCalculoAcrescimo.AcrescimoDecrescimo.NaturezaFinanceira, memoriaCalculoAcrescimo.AcrescimoDecrescimo, dataVencimento, NumeroParcela, EFormaPagamento.Boleto_Bancário);
                titulo.AdicionarGuia(guiaAcrescimoDecrescimo);
                if (titulo.EhValido) continue;

                dividaAtiva.EhValido = false;
                dividaAtiva.AdicionarMensagens(titulo.ObterMensagens());
                return;
            }
        }


        private void GerarGuiaAcompanhamento(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, Titulo titulo, CriterioCobranca criterioCobranca, DateTime dataVencimento, int usuarioID)
        {

            if(dividaAtiva.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.ValorOriginalAcompanhamento <= 0) return;

            var guia = new Guia(usuarioID, dividaAtiva.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.ValorOriginalAcompanhamento, criterioCobranca.AnoReferencia, criterioCobranca, criterioCobranca.NaturezaFinanceira, dataVencimento, NumeroParcela, EFormaPagamento.Boleto_Bancário);
            guia.Descricao = "Valor Acompanhamento"; 
            titulo.AdicionarGuia(guia);

            if (titulo.EhValido) return;
            
            dividaAtiva.AdicionarQuebrasDeRegra(titulo.ObterMensagens());
        }




        private void GerarGuiaPrincipal(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, Titulo titulo, CriterioCobranca criterioCobranca, DateTime dataVencimento, int usuarioID)
        {
            var guia = new Guia(usuarioID, dividaAtiva.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.ValorOriginal, criterioCobranca.AnoReferencia, criterioCobranca, criterioCobranca.NaturezaFinanceira, dataVencimento, NumeroParcela, EFormaPagamento.Boleto_Bancário);
            guia.ValorDesconto = dividaAtiva.UltimaMemoriaCalculoPagamento.ValorDesconto;

            titulo.AdicionarGuia(guia);
            if (titulo.EhValido) return;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(titulo.ObterMensagens());
        }
        private void GerarGuiaHonorariosDeSucumbencia(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, CriterioCobranca criterioCobranca, Titulo titulo, DateTime dataVencimento, int usuarioID)
        {
            var guia = new Guia(usuarioID, dividaAtiva.UltimaMemoriaCalculoPagamento.ValorHonorarioSucumbencia, criterioCobranca.AnoReferencia, criterioCobranca, criterioCobranca.NaturezaFinanceira, dataVencimento, NumeroParcela, EFormaPagamento.Boleto_Bancário);
            titulo.AdicionarGuia(guia);
            if (titulo.EhValido) return;

            dividaAtiva.AdicionarMensagens(titulo.ObterMensagens());
            dividaAtiva.EhValido = false;
        }
        private void GerarBoletoHonorariosDeSucumbencia(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, Titulo titulo, UsuarioLogado usuarioLogado)
        {
            var guia = titulo.Guias.Last(g => g.CriterioCobranca.TipoCriterioCobrancaID == (int)dividaAtiva.ObterTipoCriterioCobrancaHonorariosSucumbencia());
            GerarBoleto(dividaAtiva, new List<Guia> { guia }, dividaAtiva.ObterTipoCriterioCobrancaHonorariosSucumbencia().Descricao(), usuarioLogado);
        }
        private string MensagemBoleto(DividaAtivaCobrancaExecucaoFiscal dividaAtiva)
        {
            return $"EXECUÇÃO FISCAL N.{dividaAtiva.NumeroProcessoJudicial} - {dividaAtiva.OrgaoJulgador.Descricao}.";
        }
        private void GerarBoleto(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, IEnumerable<Guia> guias, string mensagemCriterio, UsuarioLogado usuarioLogado)
        {
            var boleto = boletoService.GerarBoletoBloqueandoSegundaViaManutencao(guias, dividaAtiva.ObterInteressado().Pessoa, MensagemBoleto(dividaAtiva), mensagemCriterio, usuarioLogado);
            if (boleto.EhValido) return;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(boleto.ObterMensagens());
        }
        private CriterioCobranca ObterCriterioCobranca(DividaAtivaCobrancaExecucaoFiscal dividaAtiva, ETipoCriterioCobranca tipoCriterioCobranca)
        {
            var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioCobranca != null) return criterioCobranca;

            dividaAtiva.AdicionarQuebraDeRegra("Não foi possível obter o critério de cobrança!");
            return null;
        }
        private DividaAtivaCobrancaExecucaoFiscal ObterPorID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            var dividaAtivaCobrancaExecucaoFiscal = base._repository.ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);
            if (dividaAtivaCobrancaExecucaoFiscal != null) return dividaAtivaCobrancaExecucaoFiscal;

            dividaAtivaCobrancaExecucaoFiscal = new DividaAtivaCobrancaExecucaoFiscal();
            dividaAtivaCobrancaExecucaoFiscal.AdicionarQuebraDeRegra("Não foi possível localizar o processo de execução fiscal!");
            return dividaAtivaCobrancaExecucaoFiscal;
        }
    }
}