namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.Entities.Cadastro;

    internal class ValorBuilder
    {
        private int _valorID;
        private int _tipoID;
        private string _descricao;
        private int? _ordem;
        private Tipo _tipo;

        internal static ValorBuilder CriarUmNovoValor()
        {
            return new ValorBuilder();
        }

        internal ValorBuilder ComValorID(int valorID)
        {
            _valorID = valorID;
            return this;
        }

        internal ValorBuilder ComTipoID(int tipoID)
        {
            _tipoID = tipoID;
            return this;
        }

        internal ValorBuilder ComTipo(Tipo tipo)
        {
            _tipo = tipo;
            _tipoID = tipo.TipoID;
            return this;
        }

        internal ValorBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ValorBuilder ComOrdem(int ordem)
        {
            _ordem = ordem;
            return this;
        }

        internal Valor Criar()
        {
            return new Valor
            {
                Descricao = _descricao,
                Ordem = _ordem,
                Tipo = _tipo,
                TipoID = _tipoID,
                ValorID = _valorID
            };
        }
    }
}