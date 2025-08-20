namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using ConstantTypes;
    using System.Linq;

    public partial class RecuperacaoCredito
    {
        public void CancelarDividaAtiva(int recuperacaoCreditoDividaAtivaID, int usuarioID)
        {
            VerificaSePodeCancelarOuExcluirDividaAtiva(recuperacaoCreditoDividaAtivaID);
            if (!EhValido) return;

            var dividaAtiva = DividasAtivas.First(d => d.RecuperacaoCreditoDividaAtivaID == recuperacaoCreditoDividaAtivaID);
            dividaAtiva.Cancelar(usuarioID);
            if (dividaAtiva.EhValido) return;

            EhValido = false;
            AdicionarMensagens(dividaAtiva.ObterMensagens());
        }

        public void ExcluirDividaAtiva(int recuperacaoCreditoDividaAtivaID, int usuarioID)
        {
            VerificaSePodeCancelarOuExcluirDividaAtiva(recuperacaoCreditoDividaAtivaID);
            if (!EhValido) return;

            var dividaAtiva = DividasAtivas.First(d => d.RecuperacaoCreditoDividaAtivaID == recuperacaoCreditoDividaAtivaID);
            dividaAtiva.Excluir(usuarioID);
            if (dividaAtiva.EhValido) return;

            EhValido = false;
            AdicionarMensagens(dividaAtiva.ObterMensagens());
        }

        private void VerificaSePodeCancelarOuExcluirDividaAtiva(int recuperacaoCreditoDividaAtivaID)
        {
            VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_2________Dívida);
            if (!EhValido) return;

            if (DividasAtivas.Any(d => d.RecuperacaoCreditoDividaAtivaID == recuperacaoCreditoDividaAtivaID)) return;

            AdicionarQuebraDeRegra("A Dívida Ativa informada não pertence a Recuperação de Crédito!");
        }
    }
}