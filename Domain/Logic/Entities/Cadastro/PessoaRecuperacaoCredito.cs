namespace Domain.Logic.Entities.Cadastro
{
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class Pessoa
    {
        internal bool PossuiRecuperacaoCreditoAtiva()
        {
            return RecuperacoesCreditoAtivas.Any();
        }       

        internal void VerificaSeEstaEmDiaComRecuperacaoCredito()
        {
            if (!PossuiRecuperacaoCreditoAtiva()) return;

            string protocolos;
            if (RecuperacoesCreditoAtivas.Any(r => r.NaoQuitouNenhumaParcela))
            {
                protocolos = string.Join(",", RecuperacoesCreditoAtivas.Where(r => r.NaoQuitouNenhumaParcela).Select(x => x.ProcessoAdministrativo?.NumeroProtocoloFormatado));
                AdicionarQuebraDeRegra($"{Nome} possui processo(s) de Recuperação de Crédito {string.Join(",", protocolos)} e ainda não consta pagamento de nenhuma parcela!");
                return;
            }

            if (!RecuperacoesCreditoAtivas.Any(x => x.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada))) return;

            protocolos = string.Join(",", RecuperacoesCredito.Where(x => x.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada)).Select(x => x.ProcessoAdministrativo?.NumeroProtocoloFormatado));
            AdicionarQuebraDeRegra($"{Nome} está com o(s) processo(s) de Recuperação de Crédito {protocolos} em aberto!");
        }

        protected void VerificaSeEstaEmDiaComRecuperacaoCreditoPorTipo(ETipoDividaRecuperacaoCredito tipo)
        {
            if (!PossuiRecuperacaoCreditoAtiva() || RecuperacoesCreditoAtivas.All(x => x.TipoDividaRecuperacaoCreditoValorID != tipo)) return;

            string protocolos;
            if (RecuperacoesCreditoAtivas.Any(x => x.TipoDividaRecuperacaoCreditoValorID == tipo && x.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada)))
            {
                protocolos = string.Join(",", RecuperacoesCreditoAtivas.Where(x => x.TipoDividaRecuperacaoCreditoValorID == tipo && x.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada)).Select(x => x.ProcessoAdministrativo?.NumeroProtocoloFormatado));
                AdicionarQuebraDeRegra($" {Nome} está com o(s) processo(s) de Recuperação de Crédito {tipo.Descricao()} {protocolos} em aberto!");
                return;
            }

            if (!RecuperacoesCreditoAtivas.Any(r => r.TipoDividaRecuperacaoCreditoValorID == tipo && r.NaoQuitouNenhumaParcela)) return;

            protocolos = string.Join(",", RecuperacoesCreditoAtivas.Where(r => r.TipoDividaRecuperacaoCreditoValorID == tipo && r.NaoQuitouNenhumaParcela).Select(x => x.ProcessoAdministrativo?.NumeroProtocoloFormatado));
            AdicionarQuebraDeRegra($"{Nome} possui processo(s) de Recuperação de Crédito {tipo.Descricao()} {protocolos} e ainda não consta pagamento de nenhuma parcela!");
        }

        public DateTime ObterMenorDataDeValidadeDaParcelaSemPagamentoDasRecuperacoesDeCreditosAtivas()
        {
            return RecuperacoesCreditoAtivasEmAberto.Select(rc => rc.ObterMenorDataDeValidadeDaParcelaSemPagamento()).DefaultIfEmpty(MinValue).Min();
        }

        internal void VerificaSePossuiRecuperacaoCreditoComParcelaVencidaSemPagamento()
        {
            if (!RecuperacoesCreditoAtivasEmAberto.Any() || RecuperacoesCreditoAtivasEmAberto.All(rc => !rc.ExisteParcelamentoEmAtraso)) return;

            AdicionarQuebraDeRegra($"{Nome} possui recuperação de crédito com parcelamento em atraso!");
        }


      

       
    }
}