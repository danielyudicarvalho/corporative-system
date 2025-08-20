namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using ConstantTypes;
    using ConstantTypes.GestaoPessoal;

    public partial class Colaborador
    {
        public bool PodeAtivar()
        {
            if (!EhValido) return false;

            VerificaSePodeAtivar();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            return false;
        }

        internal void Ativar(int usuarioID)
        {
            VerificaSePodeAtivar();
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoColaborador.ATIVO, usuarioID);
            AdicionarHistorico(EAcaoColaborador.Ativado, this, null, usuarioID);
        }

        private void VerificaSePodeAtivar()
        {
            VerificaSeEstaComSituacao(ESituacaoColaborador.INATIVO);
        }
    }
}