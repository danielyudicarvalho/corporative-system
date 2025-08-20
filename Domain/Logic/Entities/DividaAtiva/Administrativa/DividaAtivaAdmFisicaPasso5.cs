namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;

    public partial class DividaAtiva
    {
        internal void InformarCADIN(DividaAtivaCADIN cadin, int usuarioID)
        {
            var cobranca = ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CADIN);
            if (cobranca == null)
                cobranca = CriarNovaCobrancaCADINFisico(usuarioID);
            else if (cobranca.SituacaoValorID != ESituacaoDividaAtivaCobranca.ATIVA)
                cobranca.Ativar(usuarioID);

            cadin.EstadoValidoFisico(DataRecebimento);
            if (!cadin.EhValido)
            {
                AdicionarQuebrasDeRegra(cadin.ObterMensagens());
                return;
            }

            cobranca.InformarOuAtualizarCADIN(cadin, DataRecebimento);
            AtualizarUltimoPasso(EPassoDividaAtiva.Passo_5________Informações_do_CADIN, usuarioID);
        }

        internal void ExcluirCADIN(int usuarioID)
        {
            var dividaCadin = ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN);
            if (dividaCadin == null) return;

            dividaCadin.Excluir(usuarioID);
            AtualizarUltimoPasso(EPassoDividaAtiva.Passo_5________Informações_do_CADIN, usuarioID);
        }

        private DividaAtivaCobranca CriarNovaCobrancaCADINFisico(int usuarioID)
        {
            var valor = CobrancasAtivas.LastOrDefault()?.Valor ?? DividaAtivaAI?.ValorDevido ?? ObterValorTotalDevidoDasAnuidade();
            var cobranca = new DividaAtivaCobranca(ETipoCobrancaDividaAtiva.CADIN, EFaseDividaAtiva.Administrativa, DividaAtivaCobranca.NumeroOrdemInicial, usuarioID);
            cobranca.InformarValorProcessoFisico(valor);
            Cobrancas.Add(cobranca);
            return cobranca;
        }
    }
}