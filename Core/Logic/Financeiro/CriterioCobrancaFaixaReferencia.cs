using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro
{
    public class CriterioCobrancaFaixaReferencia
    {
        public ETipoCriterioCobranca TipoCriterioCobrancaID { get; set; }
        public long PrimaryKeyID { get; set; }
        public int? AnoReferencia { get; set; }
        public int? MesReferencia { get; set; }
    }
}
