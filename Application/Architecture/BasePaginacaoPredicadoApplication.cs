namespace Application.Architecture
{
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System;
    using System.Linq.Expressions;
    using ViewModel.Base;

    public abstract class BasePaginacaoPredicadoApplication<V, E> : BasePaginacaoApplication<V> where V : BaseViewModel, new()
    {
        protected Expression<Func<E, bool>> Predicado { get; set; }

        protected V ContarPaginacaoPredicado(V viewModel, IBaseRepositorio<E> repository)
        {
            viewModel.QtdItens = repository.ContarUtilizandoPredicado(Predicado);
            return ContarPaginacao(viewModel);
        }
    }
}