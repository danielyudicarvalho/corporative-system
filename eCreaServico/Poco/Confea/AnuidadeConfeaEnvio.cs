namespace eCreaServico.Poco.Confea
{
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.ConstantTypes;
    using Commons.Util;

    public class AnuidadeConfeaEnvio
    {
        public string CodigoCREA => "13";
        public string SituacaoAnuidadeLetra => string.IsNullOrWhiteSpace(SituacaoAnuidade.Descricao()) ? string.Empty : SituacaoAnuidade.Descricao().Substring(0, 1).ToUpper();
        public ESituacaoPagamento SituacaoAnuidade { get; set; }
        public int NumeroParcela { get; set; }
        public string NumeroBoleto { get; set; }
        public decimal ValorPago { get; set; }
        public string DataPagamento { get; set; }
        public AnuidadeProfissional AnuidadeProfissional { get; set; }
    }
}