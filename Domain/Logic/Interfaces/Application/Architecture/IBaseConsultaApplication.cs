namespace Domain.Logic.Interfaces.Application.Architecture
{
    using System.Linq;

    public interface IBaseConsultaApplication<E>
    {
        E Entidade { get; set; }
        IQueryable<E> Entidades { get; set; }
        int QtdtItens { get; set; }
        int QtdPaginas { get; set; }
        int PaginaAtual { get; set; }
        int LimitePorPagina { get; set; }

        void ConsultarPaginacao();
    }
}