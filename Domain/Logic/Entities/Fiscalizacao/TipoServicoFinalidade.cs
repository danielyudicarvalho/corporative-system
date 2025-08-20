namespace Domain.Logic.Entities.Fiscalizacao
{
    using ConstantTypes;

    public class TipoServicoFinalidade
    {
        public int TipoServicoFinalidadeID { get; set; }
        public int TipoFinalidadeID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoTipoServicoFinalidade SituacaoValorID { get; set; }

        public virtual TipoFinalidade TipoFinalidade { get; set; }
    }
}