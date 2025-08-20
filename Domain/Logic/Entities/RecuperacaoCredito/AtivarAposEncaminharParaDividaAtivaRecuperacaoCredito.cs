namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes;
    using System.Collections.Generic;

    public partial class RecuperacaoCredito
    {
        public bool PodeAtivarAposEncaminharParaDividaAtiva()
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeAtivarAposEncaminharParaDividaAtiva();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void VerificaSePodeAtivarAposEncaminharParaDividaAtiva()
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA);
            if (!EhValido) return;

            if (!PossuiBoletoResidualGerado() || !ObterBoletoResidual().EstaVencido()) return;

            AdicionarQuebraDeRegra("Não é possível ativar recuperação de crédito com boleto residual vencido!");
        }

        public void AtivarAposEncaminharParaDividaAtiva(int usuarioID)
        {
            VerificaSePodeAtivarAposEncaminharParaDividaAtiva();
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoRecuperacaoCredito.ATIVA, usuarioID);
        }
    }
}