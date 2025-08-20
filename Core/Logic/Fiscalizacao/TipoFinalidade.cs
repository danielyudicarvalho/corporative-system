namespace Core.Logic.Fiscalizacao
{
    using ConstantTypes;

    public class TipoFinalidade
    {
        public int TipoFinalidadeID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoTipoFinalidade SituacaoValorID { get; set; }
    }
}