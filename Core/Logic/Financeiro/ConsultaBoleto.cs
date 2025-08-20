using Core.Logic.ConstantTypes;

namespace Core.Logic.Financeiro
{
    public class ConsultaBoleto
    {
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public ESituacaoGuia SituacaoValorIDGuia { get; set; }
        public ESituacaoBoleto SituacaoValorIDBoleto { get; set; }
        public int? ServicoID { get; set; }
        public int? TipoCriterioCobrancaID { get; set; }
        public int? BoletoID { get; set; }
        public string NossoNumero { get; set; }
        
        public string NumeroArt { get; set; }
        public string Protocolo { get; set; }
    }
}
