using Domain.Logic.ConstantTypes.Financeiro;

namespace Domain.Logic.Entities.Financeiro
{
    public class CriterioCobrancaFaixaReferencia
    {
        public ETipoCriterioCobranca TipoCriterioCobrancaID { get; set; }
        public long PrimaryKeyID { get; set; }
        public int? AnoReferencia { get; set; }
        public int? MesReferencia { get; set; }
    }
}
