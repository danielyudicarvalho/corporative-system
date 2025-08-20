using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Art.Cub;

namespace Test.Logic.Builders.Art.Cub
{
    internal class ReferenciaCalculoCubBuilder
    {
        private int _referenciaCalculoCubID;
        private decimal _areaReferencia;
        private decimal _custoUnitarioBasico;
        private decimal _valorMinimoContrato;
        private ESituacao _situacaoValorID;

        internal static ReferenciaCalculoCubBuilder CriarUmaNovaReferenciaCalculoCubBuilder()
        {
            return new ReferenciaCalculoCubBuilder();
        }

        internal ReferenciaCalculoCubBuilder ComReferenciaCalculoCubID(int referenciaCalculoCubID)
        {
            _referenciaCalculoCubID = referenciaCalculoCubID;
            return this;
        }

        internal ReferenciaCalculoCubBuilder ComAreaReferencia(decimal areaReferencia)
        {
            _areaReferencia = areaReferencia;
            return this;
        }

        internal ReferenciaCalculoCubBuilder ComCustoUnitarioBasico(decimal custoUnitarioBasico)
        {
            _custoUnitarioBasico = custoUnitarioBasico;
            return this;
        }

        internal ReferenciaCalculoCubBuilder ComValorMinimoContrato(decimal valorMinimoContrato)
        {
            _valorMinimoContrato = valorMinimoContrato;
            return this;
        }

        internal ReferenciaCalculoCubBuilder ComSituacaoValorID(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReferenciaCalculoCub Criar()
        {
            return new ReferenciaCalculoCub
            {
                ReferenciaCalculoCubID = _referenciaCalculoCubID,
                AreaReferencia = _areaReferencia,
                CustoUnitarioBasico = _custoUnitarioBasico,
                ValorMinimoContrato = _valorMinimoContrato,
                SituacaoValorID = _situacaoValorID
            };
        }

    }
}
