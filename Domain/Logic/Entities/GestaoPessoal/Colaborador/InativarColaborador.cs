namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using ConstantTypes;
    using ConstantTypes.GestaoPessoal;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.Linq;

    public partial class Colaborador
    {
        public bool PodeInativar()
        {
            if (!EhValido) return false;

            VerificaSePodeInativar();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            return false;
        }

        internal void Inativar(int usuarioID)
        {
            VerificaSePodeInativar();
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoColaborador.INATIVO, usuarioID);
            AdicionarHistorico(EAcaoColaborador.Inativado, this, null, usuarioID);
            if (!EhValido) return;

            FinalizarEnquadramentosAtivos(usuarioID);
            if (!EhValido) return;

            FinalizarLotacoesAtivas(usuarioID);
        }

        private void VerificaSePodeInativar()
        {
            VerificaSeEstaComSituacao(ESituacaoColaborador.ATIVO);
            if (!EhValido) return;

            if (!(PessoaFisica is ProfissionalSistema profissionalSistema) || profissionalSistema.Conselheiros.All(c => c.SituacaoValorID != ESituacaoProfissionalSistemaConselheiro.ATIVO)) return;

            AdicionarQuebraDeRegra("Não é possível inativar o colaborador, pois o mesmo é um conselheiro ativo!");
        }
    }
}