namespace Test.Logic.Builders.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    internal class TipoAfastamentoColaboradorBuilder
    {

        private int tipoAfastamentoColaboradorID;
        private string descricao;

        internal static TipoAfastamentoColaboradorBuilder CriarUmNovoTipo()
        {
            return new TipoAfastamentoColaboradorBuilder();
        }

        internal TipoAfastamentoColaboradorBuilder ComTipoAfastamentoColaboradorID(int tipoAfastamentoColaboradorID)
        {
            this.tipoAfastamentoColaboradorID = tipoAfastamentoColaboradorID;
            return this;
        }

        internal TipoAfastamentoColaboradorBuilder ComDescricao(string descricao)
        {
            this.descricao = descricao;
            return this;
        }

        internal TipoAfastamentoColaborador Criar()
        {
            return new TipoAfastamentoColaborador
            {
                TipoAfastamentoColaboradorID = tipoAfastamentoColaboradorID,
                Descricao = descricao
            };
        }
    }
}
