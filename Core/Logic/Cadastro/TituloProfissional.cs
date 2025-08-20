namespace Core.Logic.Cadastro
{
    using ConstantTypes;
    using System.Collections.Generic;
    using RenovacaoTerco;

    public class TituloProfissional
    {
        public TituloProfissional()
        {
            Renovacoes = new List<ProfissionalTituloRenovacaoTerco>();
        }

        public int TituloProfissionalID { get; set; }
        public string Codigo { get; set; }
        public string TituloMasculino { get; set; }
        public string TituloFeminino { get; set; }
        public string Abreviacao { get; set; }
        public int ModalidadeCursoValorID { get; set; }
        public ENivelFormacao NivelFormacaoID { get; set; }
        public EGrupoCurso GrupoCursoValorID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public bool PodeEmitirRA { get; set; }

        public virtual Valor ModalidadeCurso { get; set; }
        public virtual ICollection<ProfissionalTituloRenovacaoTerco> Renovacoes { get; set; }
    }
}
