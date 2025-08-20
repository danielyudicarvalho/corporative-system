namespace Application.Architecture
{
    using Interfaces.Architecture;
    using System.Linq;
    using System.Linq.Expressions;
    using System;
    using Domain.Logic.Entities.Autenticacao;

    public abstract class BaseConsultaApplication<E> : IBaseConsultaApplication<E> where E : class, new()
    {
        public UsuarioLogado UsuarioLogado { get; set; }
        public Expression<Func<E, bool>> Predicado { get; set; }
        public E Entidade { get; set; }
        public IQueryable<E> Entidades { get; set; }
        public int QtdtItens { get; set; }
        public int QtdPaginas { get; set; }
        public int PaginaAtual { get; set; }
        public int LimitePorPagina { get; set; }

        public abstract void ConsultarPaginacao();
        protected abstract void PrepararParametrosDaConsulta();
        protected abstract int ContarPaginacao();
    }
}