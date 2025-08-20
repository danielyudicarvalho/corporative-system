namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes.DividaAtiva;

    public partial class DividaAtiva
    {
        internal void CriarOuAtualizarCartaCobrancaFisico(DividaAtivaCartaCobranca cartaCobranca, decimal valor, int usuarioID)
        {
            var cobranca = ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            if (cartaCobranca.DataEmissaoOuDataVencimentoOuNumeroAROuDataRecebimentoAREstaoPreenchidos())
            {
                if (cobranca == null)
                    CriarCartaCobrancaFisico(cartaCobranca, valor, usuarioID);
                else
                    AtualizarCartaCobrancaFisico(cartaCobranca, valor, usuarioID, cobranca);
            }
            else
                cobranca?.Excluir(usuarioID);

            if (!EhValido) return;

            AtualizarUltimoPasso(EPassoDividaAtiva.Passo_3________Informações_da_Carta_de_Cobrança, usuarioID);
        }

        private void CriarCartaCobrancaFisico(DividaAtivaCartaCobranca cartaCobranca, decimal valor, int usuarioID)
        {
            var cobranca = new DividaAtivaCobranca(cartaCobranca, DividaAtivaCobranca.NumeroOrdemInicial, usuarioID);
            cobranca.InformarValorProcessoFisico(valor);
            AdicionarCobranca(cobranca);
        }
        private void AtualizarCartaCobrancaFisico(DividaAtivaCartaCobranca cartaCobranca, decimal valor, int usuarioID, DividaAtivaCobranca cobranca)
        {
            cobranca.AtualizarInformacaoCartaCobranca(cartaCobranca, usuarioID);
            cobranca.InformarValorProcessoFisico(valor);
            cobranca.Ativar(usuarioID);
        }
    }
}