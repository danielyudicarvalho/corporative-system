namespace Application.Architecture
{
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Text;
    using ViewModel.Base;

    public abstract class BasePaginacaoSqlQueryApplication<V, E> : BasePaginacaoApplication<V> where V : BaseViewModel, new()
    {
        protected abstract string ColunasSelecionadas();
        protected StringBuilder SqlQuery { get; set; } = new StringBuilder();
        protected abstract string SelectComParametrosDaConsulta();

        protected V ContarPaginacaoSql(V viewModel, string coluna, IBaseRepositorio<E> repository)
        {
            viewModel.QtdItens = repository.ContarSomenteComSqlQuery(SqlQuery.ToString(), coluna);
            return base.ContarPaginacao(viewModel);
        }
    }
}