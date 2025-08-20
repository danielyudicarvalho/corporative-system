namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;

    internal class UnidadeFederativaBuilder
    {
        private int _unidadeFederativaID;
        private string _uf;
        private EConselhoRegional _conselhoRegionalID;

        internal static UnidadeFederativaBuilder CriarUmaNovaUnidadeFederativa()
        {
            return new UnidadeFederativaBuilder();
        }

        internal UnidadeFederativaBuilder ComUnidadeFederativaID(int unidadeFederativaID)
        {
            _unidadeFederativaID = unidadeFederativaID;
            return this;
        }

        internal UnidadeFederativaBuilder ComUf(string uf)
        {
            _uf = uf;
            return this;
        }

        internal UnidadeFederativaBuilder ComConselhoRegionalID(EConselhoRegional conselhoRegionalID)
        {
            _conselhoRegionalID = conselhoRegionalID;
            return this;
        }

        internal UnidadeFederativa Criar()
        {
            return new UnidadeFederativa
            {
                ConselhoRegionalID = _conselhoRegionalID,
                UF = _uf,
                UnidadeFederativaID = _unidadeFederativaID
            };
        }
    }
}