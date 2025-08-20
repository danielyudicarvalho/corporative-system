namespace Domain.Logic.Entities.Cadastro
{
    using ConstantTypes;

    public class InstituicaoCurso
    {
        public int InstituicaoCursoID { get; set; }
        public int CursoID { get; set; }
        public int InstituicaoCampusID { get; set; }
        public ESituacao SituacaoValorID { get; set; }

        public virtual Curso Curso { get; set; }
        public virtual InstituicaoCampus InstituicaoCampus { get; set; }
    }
}
