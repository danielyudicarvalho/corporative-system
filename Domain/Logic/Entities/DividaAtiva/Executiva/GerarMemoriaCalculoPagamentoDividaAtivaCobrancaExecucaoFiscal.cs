namespace Domain.Logic.Entities.DividaAtiva.Executiva
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Financeiro;
    using System.Linq;
    public partial class DividaAtivaCobrancaExecucaoFiscal
    {
        public bool PodeGerarMemoriaCalculoPagamento()
        {
            if (SituacaoValorID != ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL) return false;

            if (ProcessoAdministrativo == null || ProcessoAdministrativo.SituacaoValorID != ESituacaoProcessoAdministrativo.ATIVO) return false;

            if (DividaAtivaCobranca == null) return false;

            if (DividaAtivaCobranca.ControlePagamentoValido == null) return true;

            if (DividaAtivaCobranca.ControlePagamentoValido.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO && DividaAtivaCobranca.ControlePagamentoValido?.Pagamento?.DividaAtivaTermoConfissao?.SituacaoValorID != ESituacaoDividaAtivaTermoConfissao.RESCINDIDO
                || DividaAtivaCobranca.ControlePagamentoValido.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.CANCELADO
                || (DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.PossuiPagamentoComBaixaAutomatica() && DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.Saldo <=0)
                || DividaAtivaCobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao != null && DividaAtivaCobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO) return false;

            return true;
        }

        public void VerificaSePodeGerarMemoriaCalculoPagamento()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL);

            VerificaSeDataPeticaoFoiInformada();

            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            if (DividaAtivaCobranca.ControlePagamentoValido == null) return;

            DividaAtivaCobranca.ControlePagamentoValido.VerificaSePodeGerarMemoriaCalculoPagamento();
            if (DividaAtivaCobranca.ControlePagamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(DividaAtivaCobranca.ControlePagamentoValido.ObterMensagens());
        }

        internal string ObterDescricaoParaMemoriaCalculo()
        {
            return $"Ação Nº <b>{NumeroProcessoJudicial}</b> <br> Data Petição Inicial: <b>{DataPeticao.DateToStr()}</b> <br> Valor Original: <b>{ObterValorInicialParaCalculo():C}</b>.";
        }

        public void GerarMemoriaCalculoPagamento(DividaAtivaCobrancaExecFiscMemoriaPag memoriaCalculoPagamento, CriterioCobranca criterioCobrancaHonorarioSucumbencia, int usuarioID)
        {
            var valorAtualizadoAcao = memoriaCalculoPagamento.MemoriaCalculoAcao?.ValorAtualizado ?? 0;

            memoriaCalculoPagamento.ValorAtualizadoSemDesconto = valorAtualizadoAcao + memoriaCalculoPagamento.ItensAcompanhamento.Sum(ia => ia.MemoriaCalculoAcompanhamento.ValorAtualizado);
            memoriaCalculoPagamento.ValorDesconto = memoriaCalculoPagamento.ItensDeDesconto.Sum(d => d.ValorDesconto ?? 0);

            ValidarPercentualHonorarioSucumbencia(criterioCobrancaHonorarioSucumbencia, memoriaCalculoPagamento.PercentualHonorarioSucumbencia);
            if (!EhValido) return;

            if (memoriaCalculoPagamento.PercentualHonorarioSucumbencia > 0)
            {
                memoriaCalculoPagamento.ValorHonorarioSucumbencia = decimal.Round(valorAtualizadoAcao / 100 * memoriaCalculoPagamento.PercentualHonorarioSucumbencia, 2);
                memoriaCalculoPagamento.MemoriaCalculoFinal?.AdicionarDescricaoAoCalculo(memoriaCalculoPagamento.ObterDescricaoCalculoHonorarioSucumbencia());
            }

            AdicionarMemoriaCalculoPagamento(memoriaCalculoPagamento);
        }

        public void CancelarPagamento(int usuarioID)
        {
            VerificaSePodeCancelarControlePagamento();
            if (!EhValido) return;

            DividaAtivaCobranca.CancelarPagamento(usuarioID);
            if (EhValido) return;

            AdicionarQuebrasDeRegra(DividaAtivaCobranca.ObterMensagens());
        }

        private void VerificaSePodeCancelarControlePagamento()
        {
            DividaAtivaCobranca.VerificaSePodeCancelarControlePagamento();
            if (DividaAtivaCobranca.EhValido) return;

            AdicionarQuebrasDeRegra(DividaAtivaCobranca.ObterMensagens());
        }
        private void ValidarPercentualHonorarioSucumbencia(CriterioCobranca criterioCobrancaHonorarioSucumbencia, int percentualHonorarioSucumbencia)
        {
            if (criterioCobrancaHonorarioSucumbencia == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o critério de honorário de sucumbência!");
                return;
            }

            if (!new[]
            {
                ETipoCriterioCobranca.Honorários_de_Sucumbência_PF,
                ETipoCriterioCobranca.Honorários_de_Sucumbência_PJ
            }.Contains((ETipoCriterioCobranca)criterioCobrancaHonorarioSucumbencia.TipoCriterioCobrancaID))
            {
                AdicionarQuebraDeRegra("O critério informado não é do tipo honorário de sucumbência!");
                return;
            }

            if (PossuiPagamentoHonorariosSucumbencia() || criterioCobrancaHonorarioSucumbencia.ObterFaixaPeloIntervalo(percentualHonorarioSucumbencia) != null) return;

            AdicionarQuebraDeRegra("O percentual de honorário de sucumbência informado está inválido!");
        }
    }
}