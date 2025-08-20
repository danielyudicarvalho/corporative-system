namespace Domain.Logic.Interfaces.Repository.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IExpedienteRepository : IBaseRepositorio<Expediente>
    {
        Expediente ObterValido();
        Expediente ObterValidoPorPerfil(int perfilID);
        IQueryable<Expediente> ObterValidos();
    }
}
