namespace Test.Logic.Builders.Receituario
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario;

    internal class UnidadeMedidaAgrotoxicoBuilder
    {
        private int _codigoUnidadeMedidaIagroID;
        private string _nome;
        private string _sigla;
        private ESituacao _situacaoValorID;
        private bool _ehQuantidadeTotal;

        internal static UnidadeMedidaAgrotoxicoBuilder CriarUmNovaUnidadeMedidaAgrotoxico()
        {
            return new UnidadeMedidaAgrotoxicoBuilder();
        }

        internal UnidadeMedidaAgrotoxicoBuilder ComCodigoUnidadeMedidaIagroID(int codigoUnidadeMedidaIagroID)
        {
            _codigoUnidadeMedidaIagroID = codigoUnidadeMedidaIagroID;
            return this;
        }

        internal UnidadeMedidaAgrotoxicoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal UnidadeMedidaAgrotoxicoBuilder ComSigla(string sigla)
        {
            _sigla = sigla;
            return this;
        }

        internal UnidadeMedidaAgrotoxicoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal UnidadeMedidaAgrotoxicoBuilder SendoQuantidadeTotal()
        {
            _ehQuantidadeTotal = true;
            return this;
        }

        internal UnidadeMedidaAgrotoxico Criar()
        {
            return new UnidadeMedidaAgrotoxico
            {
                CodigoUnidadeMedidaIagroID = _codigoUnidadeMedidaIagroID,
                EhQuantidadeTotal = _ehQuantidadeTotal,
                Nome = _nome,
                Sigla = _sigla,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}