using System.Collections.Generic;

namespace Domain.Logic.Entities.Cadastro
{
    public class Curso
    {
        public int CursoID { get; set; }
        public string Nome { get; set; }
        public int RegistroNacional { get; set; }
        public int? TituloProfissionalID { get; set; }

        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual ICollection<InstituicaoCurso> Instituicoes { get; set; }
    }
}
