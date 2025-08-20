namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Art.Tos;
    public class RestricaoRelato
    {
        public int RestricaoRelatoID { get; set; }

        public int RelatoID { get; set; }
        public virtual Relato Relato { get; set; }

        public int AtividadeArtID { get; set; }
        public virtual AtividadeArt AtividadeArt { get; set; }

        public int TipoObraServicoArtID { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoArt { get; set; }

        public int? TipoObraServicoComplementoArtID { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoComplementoArt { get; set; }

        public string Motivo { get; set; }
    }
}
