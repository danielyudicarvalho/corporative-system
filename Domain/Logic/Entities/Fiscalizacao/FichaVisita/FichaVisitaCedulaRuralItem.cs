namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using Art;
    using ConstantTypes.Fiscalizacao;
    using Receituario;

    public class FichaVisitaCedulaRuralItem
    {
        public int FichaVisitaCedulaRuralItemID { get; set; }
        public int FichaVisitaID { get; set; }
        public int TipoFinalidadeID { get; set; }
        public int? TipoServicoFinalidadeID { get; set; }
        public int? CulturaID { get; set; }
        public ETipoDescricaoItemCedulaRural? TipoDescricaoValorID { get; set; }
        public string Descricao { get; set; }
        public decimal? Area { get; set; }
        public int? UnidadeMedidaID { get; set; }

        public virtual FichaVisita FichaVisita { get; set; }
        public virtual TipoFinalidade TipoFinalidade { get; set; }
        public virtual TipoServicoFinalidade TipoServicoFinalidade { get; set; }
        public virtual Cultura Cultura { get; set; }
        public virtual UnidadeAtividadeArt UnidadeMedida { get; set; }

        public FichaVisitaCedulaRuralItem Clone()
        {
            return new FichaVisitaCedulaRuralItem
            {
                TipoFinalidadeID = TipoFinalidadeID,
                TipoServicoFinalidadeID = TipoServicoFinalidadeID,
                CulturaID = CulturaID,
                TipoDescricaoValorID = TipoDescricaoValorID,
                Descricao = Descricao,
                Area = Area,
                UnidadeMedidaID = UnidadeMedidaID
            };
        }
    }
}
