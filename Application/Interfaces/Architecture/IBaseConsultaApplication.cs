namespace Application.Interfaces.Architecture
{
    using System;
    using System.Linq.Expressions;
    using Domain.Logic.Entities.Autenticacao;
    using System.Linq;

    public interface IBaseConsultaApplication<E>
    {
        UsuarioLogado UsuarioLogado { get; set; }
        Expression<Func<E, bool>> Predicado { get; set; }
        E Entidade { get; set; }
        IQueryable<E> Entidades { get; set; }
        int QtdtItens { get; set; }
        int QtdPaginas { get; set; }
        int PaginaAtual { get; set; }
        int LimitePorPagina { get; set; }

        void ConsultarPaginacao();
    }
}