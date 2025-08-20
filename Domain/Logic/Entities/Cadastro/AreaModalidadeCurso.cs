namespace Domain.Logic.Entities.Cadastro
{
    using Administracao;

    public class AreaModalidadeCurso
    {
        public int AreaID { get; set; }
        public int ModalidadeCursoValorID { get; set; }

        public virtual Area Area { get; set; }
        public virtual Valor ModalidadeCurso { get; set; }
    }
}
