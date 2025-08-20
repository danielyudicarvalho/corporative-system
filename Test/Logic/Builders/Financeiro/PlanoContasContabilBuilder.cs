namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;

    internal class PlanoContasContabilBuilder
    {
        private int _planoContasContabilID;
        private string _codigo;
        private string _codigoResumido;
        private string _nomeConta;
        private ESituacao _situacaoValorID;

        internal static PlanoContasContabilBuilder CriarUmNovoPlanoContasContabil()
        {
            return new PlanoContasContabilBuilder();
        }

        internal PlanoContasContabilBuilder ComPlanoContasContabilID(int planoContasContabilID)
        {
            _planoContasContabilID = planoContasContabilID;
            return this;
        }

        internal PlanoContasContabilBuilder ComCodigo(string codigo)
        {
            _codigo = codigo;
            return this;
        }

        internal PlanoContasContabilBuilder ComCodigoResumido(string codigoResumido)
        {
            _codigoResumido = codigoResumido;
            return this;
        }

        internal PlanoContasContabilBuilder ComNomeConta(string nomeConta)
        {
            _nomeConta = nomeConta;
            return this;
        }

        internal PlanoContasContabilBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal PlanoContasContabil Criar()
        {
            return new PlanoContasContabil
            {
                SituacaoValorID = _situacaoValorID,
                Codigo = _codigo,
                CodigoResumido = _codigoResumido,
                NomeConta = _nomeConta,
                PlanoContasContabilID = _planoContasContabilID
            };
        }
    }
}