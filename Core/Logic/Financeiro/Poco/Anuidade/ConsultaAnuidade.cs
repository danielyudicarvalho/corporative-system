using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro.Poco.Anuidade
{
    using ConstantTypes;

    public class ConsultaAnuidade
    {
        public string CpfCnpj { get; set; }
        public int? Exercicio { get; set; }
        public ETipoCriterioCobrancaAnuidade? TipoCriterioCobrancaID { get; set; }
    }
}
