using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro
{
    using ConstantTypes;

    public class Divida
    {
        public int Exercicio { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorCorrigido { get; set; }
        public decimal ValorAtualizado { get; set; }
        public decimal ValorDesconto { get; set; }
        public decimal? ValorMora { get; set; }
        public ETipoCriterioCobranca TipoCriterioCobranca { get; set; }
        public int CriterioCobrancaID { get; set; }
        public int QuantidadeParcelas { get; set; }
        public int? TituloID { get; set; }
        public string NossoNumero { get; set; }
        public bool GeraTitulo { get; set; }
        public Titulo Titulo { get; set; }
        public bool EhMulta { get; set; }
    }
}
