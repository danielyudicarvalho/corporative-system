namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes.DividaAtiva;
    using System;

    public partial class DividaAtiva
    {
        internal void AtualizarInformacaoProtesto(DateTime? dataEnvioProtesto, DateTime? dataProtesto, int? cartorioID, int usuarioID)
        {
            var cobranca = ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Protesto);
            if (dataEnvioProtesto.HasValue || dataProtesto.HasValue)
            {
                var certidao = ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva;
                certidao.DataEnvioProtesto = dataEnvioProtesto;
                certidao.DataProtesto = dataProtesto;
                certidao.CartorioID = cartorioID;

                if (cobranca == null)
                {
                    cobranca = new DividaAtivaCobranca(ETipoCobrancaDividaAtiva.Protesto, FaseValorID, certidao, DividaAtivaCobranca.NumeroOrdemInicial, usuarioID);
                    cobranca.InformarValorProcessoFisico(ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).Valor);
                    AdicionarCobranca(cobranca);
                    if (!EhValido) return;

                    AtualizarUltimoPasso(EPassoDividaAtiva.Passo_6________Informações_do_Protesto, usuarioID);
                    return;
                }

                cobranca.AtualizarInformacaoProtesto(certidao, usuarioID);
                cobranca.Ativar(usuarioID);
                AtualizarUltimoPasso(EPassoDividaAtiva.Passo_6________Informações_do_Protesto, usuarioID);
                return;
            }

            cobranca?.Excluir(usuarioID);
            AtualizarUltimoPasso(EPassoDividaAtiva.Passo_6________Informações_do_Protesto, usuarioID);
        }

        internal void VerificaSePodeConcluirInformacaoProtesto()
        {
            if (!PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto)) return;

            VerificaSePreencheuDadosInformacaoCDA();
            VerificaSePossuiCobrancaAtivaCADINParaProtesto();
        }
    }
}