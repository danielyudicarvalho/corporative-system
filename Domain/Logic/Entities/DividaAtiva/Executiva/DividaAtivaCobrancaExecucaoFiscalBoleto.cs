namespace Domain.Logic.Entities.DividaAtiva.Executiva
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Financeiro;
    using Financeiro;
    using Financeiro.Boleto;
    using MemoriaCalculo;
    using System.Linq;
    using static System.DateTime;

    public partial class DividaAtivaCobrancaExecucaoFiscal
    {
        public Boleto ObterBoletoPorBoletoID(int boletoID)
        {
            return DividaAtivaCobranca.ControlePagamentoValido?.Pagamento?.TituloHonorariosSucumbencia?.ObterBoletoPorId(boletoID) ?? DividaAtivaCobranca?.ControlePagamentoValido?.Pagamento?.Titulo?.ObterBoletoPorId(boletoID);
        }

        public ETipoCriterioCobranca ObterTipoCriterioCobrancaHonorariosSucumbencia()
        {
            if (ObterInteressado()?.TipoPessoa == null) return 0;

            return ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.Honorários_de_Sucumbência_PF : ETipoCriterioCobranca.Honorários_de_Sucumbência_PJ;
        }

        public ETipoCriterioCobranca ObterTipoCriterioCobrancaExecutivo()
        {
            if (ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA)
            {
                return TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade ?
                    ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PF_Tributária_____Anuidades_________ :
                    ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;
            }

            return TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade ?
                ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PJ_Tributária_____Anuidades_________ :
                ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PJ_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;
        }


        public bool PossuiPagamentoHonorariosSucumbencia()
        {
            return  DividaAtivaCobranca.ControlesDePagamentosAtivos.Any(x =>
                x.Pagamento?.TituloHonorariosSucumbencia?.PossuiPagamentoComBaixaAutomatica() ?? false);
        }

        public bool PodeGerarBoleto()
        {
            return SituacaoValorID == ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL
                && UltimaMemoriaCalculoPagamento != null
                && UltimaMemoriaCalculoPagamento.DataCadastro.Date == Today
                && !DividaAtivaCobranca.SituacaoPagamentoValorID.HasValue 
                && DividaAtivaCobranca.ControlePagamentoValido?.Pagamento?.DividaAtivaTermoConfissao == null;
        }

        public bool PodeGerarBoletoHonorariosSucumbencia()
        {
            return SituacaoValorID == ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL
                   && UltimaMemoriaCalculoPagamento != null
                   && DividaAtivaCobranca.PossuiPagamentoAtivo()
                   && !DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbenciaID.HasValue
                   && !PossuiPagamentoHonorariosSucumbencia();
        }

        internal void VerificaSePodeGerarBoleto()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL);

            if (UltimaMemoriaCalculoPagamento == null || UltimaMemoriaCalculoPagamento.DataCadastro.Date != Today)
                AdicionarQuebraDeRegra($"Não existe memória de cálculo para a data atual ({Today.ToShortDateString()})!");

            if (DividaAtivaCobranca.SituacaoPagamentoValorID.HasValue)
                AdicionarQuebraDeRegra($"Não é possível gerar boleto pois o processo está {DividaAtivaCobranca.SituacaoPagamentoValorID.Descricao()}!");

            if (DividaAtivaCobranca.ControlePagamentoValido?.Pagamento?.DividaAtivaTermoConfissao == null) return;

            AdicionarQuebraDeRegra("Não é possível gerar boleto pois o processo está sen do cobrado por termo de confissão!");
        }

        internal void VerificaSePodeGerarTituloDeHonorarioSucumbencia()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL);

            DividaAtivaCobranca.VerificaSePossuiPagamentoAtivo();

            if (!DividaAtivaCobranca.EhValido)
            {
                AdicionarMensagens(DividaAtivaCobranca.ObterMensagens());
                EhValido = false;
            }
            else if (DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbenciaID.HasValue)
                AdicionarQuebraDeRegra("A dívida já possuí título financeiro de honorários de sucumbência!");
        }


        internal void AdicionarTituloHonorariosSucumbenciaNoControlePagamentoValido(Titulo tituloHonorariosSucumbencia, int usuarioID)
        {
            VerificaSePodeGerarTituloDeHonorarioSucumbencia();

            if (!EhValido) return;


            DividaAtivaCobranca.ControlePagamentoValido.Pagamento.ConfiguraTituloFinanceiroHonorariosSucumbencia(tituloHonorariosSucumbencia);
            DividaAtivaCobranca.ControlePagamentoValido.Pagamento.AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        public void AdicionarTituloFinanceiroNaCobranca(Titulo tituloProcesso, Titulo tituloHonorariosSucumbencia, int usuarioID)
        {
            VerificaSePodeGerarBoleto();
            if (!EhValido) return;

            DividaAtivaCobranca.AdicionarControlePagamento(UltimaMemoriaCalculoPagamento, tituloProcesso, tituloHonorariosSucumbencia, usuarioID);
            if (!DividaAtivaCobranca.EhValido)
            {
                AdicionarMensagens(DividaAtivaCobranca.ObterMensagens());
                EhValido = false;
                return;
            }

            DividaAtivaCobranca.AtribuirSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO, usuarioID);
        }

        internal void VerificaSePodeGerar2ViaDeBoleto()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL);
            DividaAtivaCobranca.VerificaSeEstaComSituacaoDePagamento(new []{ ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO,ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE, ESituacaoPagamentoDividaAtivaCobranca.PARCELADO});
            if (DividaAtivaCobranca.EhValido) return;

            EhValido = false;
            AdicionarMensagens(DividaAtivaCobranca.ObterMensagens());
        }

        internal void InformarMemoriaCalculoE2ViaBoleto(DividaAtivaMemoriaCalculo memoriaCalculo, Boleto boleto, int usuarioID)
        {
            VerificaSePodeGerar2ViaDeBoleto();
            if (!EhValido) return;

            if (boleto.Guias.Any(t => t.TituloID == DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbenciaID)) return;

            DividaAtivaCobranca.ControlePagamentoValido.Pagamento.InformarMemoriaCalculo2Via(memoriaCalculo, boleto, usuarioID);
            if (DividaAtivaCobranca.ControlePagamentoValido.EhValido) return;

            AdicionarMensagens(DividaAtivaCobranca.ControlePagamentoValido.ObterMensagens());
            EhValido = false;
        }
    }
}