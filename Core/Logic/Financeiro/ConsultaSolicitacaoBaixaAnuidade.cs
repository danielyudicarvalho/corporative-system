using Core.Logic.ConstantTypes;

namespace Core.Logic.Financeiro
{
    public class ConsultaSolicitacaoBaixaAnuidade
    {
        public string CPF { get; set; }
        public string Nome { get; set; }
        public int? Ano { get; set; }
        public string Protocolo { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidade? SituacaoValorID { get; set; }
    }
}
