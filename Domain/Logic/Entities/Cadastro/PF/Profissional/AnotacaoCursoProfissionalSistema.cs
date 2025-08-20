namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using System.Linq;

    public partial class ProfissionalSistema
    {
        public void AdicionarAnotacaoCurso(ProfissionalSistemaAnotacaoCurso anotacaoCursoTela, int usuarioID)
        {
            var anotacaoCurso = new ProfissionalSistemaAnotacaoCurso(anotacaoCursoTela.NomeCurso, anotacaoCursoTela.InstituicaoEnsino, anotacaoCursoTela.TipoValorID, anotacaoCursoTela.Descricao, anotacaoCursoTela.DataInicio, anotacaoCursoTela.DataConclusao, usuarioID);
            if (anotacaoCurso.EstadoValido())
            {
                Cursos.Add(anotacaoCurso);
                return;
            }

            AdicionarQuebrasDeRegra(anotacaoCurso.ObterMensagens());
        }

        public void CancelarAnotacaoCurso(int profissionalSistemaAnotacaoCursoID, int usuarioID)
        {
            var anotacaoCurso = CursosAtivos.FirstOrDefault(c => c.ProfissionalSistemaAnotacaoCursoID == profissionalSistemaAnotacaoCursoID);
            if (anotacaoCurso == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a anotação de curso!");
                return;
            }

            anotacaoCurso.Cancelar(usuarioID);
            if (anotacaoCurso.EhValido) return;

            AdicionarQuebrasDeRegra(anotacaoCurso.ObterMensagens());
        }
    }
}