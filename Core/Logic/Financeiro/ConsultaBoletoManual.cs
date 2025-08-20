using Core.Logic.ConstantTypes;

namespace Core.Logic.Financeiro
{
    public class ConsultaBoletoManual
    {
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        
        //public ESituacaoGuia SituacaoValorIDGuia { get; set; }
        //public ESituacaoBoleto SituacaoValorIDBoleto { get; set; }
        
        public int? TipoCriterioCobrancaID { get; set; }
        public int? TituloID { get; set; }
        public string NossoNumero { get; set; }
    }
}