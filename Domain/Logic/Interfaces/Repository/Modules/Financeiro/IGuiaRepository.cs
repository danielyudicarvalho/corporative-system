namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro
{
    using Entities.Financeiro;
    using Architecture;
    using System.Linq;

    public interface IGuiaRepository : IBaseRepositorio<Guia>
    {
        IQueryable<Guia> ObterGuiasAtivasPorNumeroDeParcelaETituloID(int numeroParcela, int tituloID);
    }
}