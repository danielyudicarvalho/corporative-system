namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Collections.Generic;

    internal class TipoBuilder
    {
        private int _tipoID;
        private string _descricao;
        private readonly List<Valor> _valores = new List<Valor>();

        internal static TipoBuilder CriarUmNovoTipo()
        {
            return new TipoBuilder();
        }

        internal TipoBuilder ComTipoID(int tipoID)
        {
            _tipoID = tipoID;
            return this;
        }

        internal TipoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal TipoBuilder AdicionarValor(Valor valor)
        {
            _valores.Add(valor);
            return this;
        }

        internal Tipo Criar()
        {
            return new Tipo
            {
                Descricao = _descricao,
                TipoID = _tipoID,
                Valores = _valores
            };
        }
    }
}