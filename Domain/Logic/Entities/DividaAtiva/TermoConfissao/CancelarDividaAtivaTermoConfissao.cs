namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;

    public partial class DividaAtivaTermoConfissao
    {
        public bool PodeCancelar()
        {
            return !new[] { ESituacaoDividaAtivaTermoConfissao.CANCELADO, ESituacaoDividaAtivaTermoConfissao.RESCINDIDO }.Contains(SituacaoValorID)
                && PodeCancelarOuSolicitarAssinatura()
                && PagamentosAtivos.All(pagamento => !pagamento.TituloPossuiPagamentoComBaixaAutomatica());
        }

        internal void VerificaSePodeCancelar()
        {
            if (new[] { ESituacaoDividaAtivaTermoConfissao.CANCELADO, ESituacaoDividaAtivaTermoConfissao.RESCINDIDO }.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Não é permitido cancelar termo de confissão {SituacaoValorID.Descricao().ToLower()}!");

            VerificaSeProcessoAdministrativoEstaAtivo();
            VerificaSePagamentoPossuiPagamentoComBaixaAutomatica();
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar();
            if (!EhValido) return;

            //CancelarParcelas(usuarioID);
            //if (!EhValido) return;

            AtribuirSituacaoAdicionandoHistorico(ESituacaoDividaAtivaTermoConfissao.CANCELADO, EAcaoDividaAtivaTermoConfissao.Cancelado, usuarioID);
        }

        private void VerificaSePagamentoPossuiPagamentoComBaixaAutomatica()
        {
            if (PagamentosAtivos.All(pagamento => !pagamento.TituloPossuiPagamentoComBaixaAutomatica())) return;

            AdicionarQuebraDeRegra("Não é possível cancelar termo de confissão que possua pagamento informado!");
        }
        private void CancelarParcelas(int usuarioID)
        {
            foreach (var parcela in ParcelasAtivas)
            {
                parcela.Cancelar(usuarioID);
                if (parcela.EhValido) continue;

                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
            }
        }
    }
}