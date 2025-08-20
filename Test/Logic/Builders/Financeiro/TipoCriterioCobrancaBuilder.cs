namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Financeiro;

    internal class TipoCriterioCobrancaBuilder
    {
        private int _tipoCriterioCobrancaID;
        private string _descricao;
        private ETipoPessoa _tipoPessoaValorID;
        private ETipoFormacaoCriterio? _tipoFormacaoCriterioValorID;
        private bool _podeGerarSegundaViaBoleto;

        internal static TipoCriterioCobrancaBuilder CriarUmNovoTipoCriterioCobranca()
        {
            return new TipoCriterioCobrancaBuilder();
        }

        internal TipoCriterioCobrancaBuilder ComTipoCriterioCobrancaID(int tipoCriterioCobrancaID)
        {
            _tipoCriterioCobrancaID = tipoCriterioCobrancaID;
            return this;
        }

        internal TipoCriterioCobrancaBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal TipoCriterioCobrancaBuilder ComTipoPessoa(ETipoPessoa tipoPessoaValorID)
        {
            _tipoPessoaValorID = tipoPessoaValorID;
            return this;
        }

        internal TipoCriterioCobrancaBuilder ComTipoFormacaoCriterio(ETipoFormacaoCriterio tipoFormacaoCriterioValorID)
        {
            _tipoFormacaoCriterioValorID = tipoFormacaoCriterioValorID;
            return this;
        }

        internal TipoCriterioCobrancaBuilder PodendoGerarSegundaViaBoleto()
        {
            _podeGerarSegundaViaBoleto = true;
            return this;
        }

        internal TipoCriterioCobranca Criar()
        {
            return new TipoCriterioCobranca
            {
                Descricao = _descricao,
                PodeGerarSegundaViaBoleto = _podeGerarSegundaViaBoleto,
                TipoCriterioCobrancaID = _tipoCriterioCobrancaID,
                TipoFormacaoCriterioValorID = _tipoFormacaoCriterioValorID,
                TipoPessoaValorID = _tipoPessoaValorID
            };
        }
    }
}