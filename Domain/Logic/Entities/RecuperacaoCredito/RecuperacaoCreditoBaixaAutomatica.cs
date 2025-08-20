namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using ConstantTypes;
    using System.Linq;

    public partial class RecuperacaoCredito
    {
        public void AtualizarPagamentoPorRetornoBancario(int usuarioID)
        {
            if (!ExisteParcelaParaSerBaixadaPorRetornoBancario()) return;

            foreach (var parcela in Parcelas.Where(x => x.SituacaoBaixaValorID != ESituacaoBaixaRecuperacaoCredito.BAIXADO_AUTOMÁTICO && x.BoletoID.HasValue && x.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO))
            {
                parcela.BaixarAutomatica(usuarioID);

                if (parcela.EhValido && parcela.ValidarBaixaAutomatica()) continue;

                AdicionarMensagens(parcela.ObterMensagens());
                EhValido = false;
                return;
            }

            AtualizarTotalDeParcelasPagas();
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);

            if (TotalParcelas == TotalParcelasPagas)
                SituacaoPagamentoValorID = ESituacaoPagamentoRecuperacaoCredito.PAGO;
        }

        internal bool ExisteParcelaParaSerBaixadaPorRetornoBancario()
        {
            return Parcelas.Any(x => x.SituacaoBaixaValorID != ESituacaoBaixaRecuperacaoCredito.BAIXADO_AUTOMÁTICO && x.BoletoID.HasValue && x.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO);
        }

        private void AtualizarTotalDeParcelasPagas()
        {
            TotalParcelasPagas = ParcelasAtivas.Count(x => x.ParcelaEstaPaga);
        }
    }
}