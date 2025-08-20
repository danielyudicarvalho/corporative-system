namespace Domain.Logic.Entities.Fiscalizacao.DefesaRecurso
{
    using Art;
    using ConstantTypes.Art;

    public class ArtRrtDefesaRecurso
    {
        public int ArtRrtDefesaRecursoID { get; set; }
        public string Numero { get; set; }
        public ETipoArt? TipoArtValorID { get; set; }
        public int? ArtID { get; set; }
        public int DefesaRecursoID { get; set; }

        public virtual DefesaRecurso DefesaRecurso { get; set; }
        public virtual Art Art { get; set; }
    }
}
