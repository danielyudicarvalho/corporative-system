namespace Domain.Logic.Entities.DividaAtiva
{
    using Commons.Util;
    using ConstantTypes.DividaAtiva;

    public partial class DividaAtiva
    {
        internal void CriaOuAtualizaCDAFisico(DividaAtivaCertidao certidaoDividaAtiva, decimal valor, int usuarioID)
        {
            var cobranca = ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA);
            if (certidaoDividaAtiva.NumeroOuDataEmissaoEstaoPreenchidos())
            {
                if (cobranca == null)
                    CriarNovaCobrancaCDAFisico(certidaoDividaAtiva, valor, usuarioID);
                else
                    AtualizarCDAFisico(certidaoDividaAtiva, valor, usuarioID, cobranca);
            }
            else
                cobranca?.Excluir(usuarioID);

            if (!EhValido) return;
            AtualizarUltimoPasso(EPassoDividaAtiva.Passo_4________Informações_da_CDA_____Certidão_de_Dívida_Ativa_________, usuarioID);
        }

        internal void VerificaSePreencheuDadosInformacaoCDA()
        {
            if (!PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA))
                AdicionarQuebraDeRegra($"Obrigatório informar o {EPassoDividaAtiva.Passo_4________Informações_da_CDA_____Certidão_de_Dívida_Ativa_________.Descricao()}!");
        }

        private void AtualizarCDAFisico(DividaAtivaCertidao certidaoDividaAtiva, decimal valor, int usuarioID, DividaAtivaCobranca dividaAtivaCobranca)
        {
            dividaAtivaCobranca.InformarValorProcessoFisico(valor);
            dividaAtivaCobranca.AtualizarInformacaoCDA(certidaoDividaAtiva, usuarioID);
            dividaAtivaCobranca.Ativar(usuarioID);
        }
        private void CriarNovaCobrancaCDAFisico(DividaAtivaCertidao certidaoDividaAtiva, decimal valor, int usuarioID)
        {
            var cobranca = new DividaAtivaCobranca(ETipoCobrancaDividaAtiva.CDA, FaseValorID, certidaoDividaAtiva, DividaAtivaCobranca.NumeroOrdemInicial, usuarioID);
            cobranca.InformarValorProcessoFisico(valor);
            AdicionarCobranca(cobranca);
        }
    }
}