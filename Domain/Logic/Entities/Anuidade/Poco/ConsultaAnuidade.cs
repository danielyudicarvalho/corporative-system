using Domain.Logic.ConstantTypes.Financeiro;

namespace Domain.Logic.Entities.Anuidade.Poco
{
    public class ConsultaAnuidade
    {
        public string CpfCnpj { get; set; }
        public int? Exercicio { get; set; }
        public ETipoCriterioCobrancaAnuidade? TipoCriterioCobrancaID { get; set; }
    }
}
