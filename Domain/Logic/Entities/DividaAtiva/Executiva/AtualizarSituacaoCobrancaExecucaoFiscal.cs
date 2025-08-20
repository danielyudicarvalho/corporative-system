namespace Domain.Logic.Entities.DividaAtiva.Executiva
{
    using System.Linq;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    public partial class DividaAtivaCobrancaExecucaoFiscal
    {
        public bool PodeAlterarSituacao()
        {
            return new[] {ESituacaoDividaAtivaExecutiva.EMBARGADO, ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL}
                .Contains(SituacaoValorID);
        }

        public void AlterarSituacao(string justificativa, int usuarioID)
        {
            VerificaSeEstaComSituacao(new[] {ESituacaoDividaAtivaExecutiva.EMBARGADO, ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL});

            if(!EhValido) return;

            SituacaoValorID = SituacaoValorID == ESituacaoDividaAtivaExecutiva.EMBARGADO
                ? ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL
                : ESituacaoDividaAtivaExecutiva.EMBARGADO;

            Justificativa = justificativa;
            AdicionarMovimento(EAcaoDividaAtivaCobrancaExecucaoFiscal.Alterar_Situação,usuarioID);
        }
    }
}
