using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Anuidade.Poco
{
    public class ConsultaSolicitacaoBaixaAnuidadePoco
    {
        public string Cpf { get; set; }
        public string Nome { get; set; }
        public int? Ano { get; set; }
        public string NumeroProtocolo { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidade? SituacaoValorID { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao? SituacaoAprovacaoValorID { get; set; }
    }
}