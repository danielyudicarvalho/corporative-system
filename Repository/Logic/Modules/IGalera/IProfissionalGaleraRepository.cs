namespace Repository.Logic.Modules.IGalera
{
    using Domain.Logic.Interfaces.Repository.Architecture;
    using Domain.Logic.Entities.Galera;

    public interface IProfissionalGaleraRepository : IBaseRepositorio<ProfissionalSistemaLegado>
    {
        bool GerarAcesso(ProfissionalSistemaLegado profissional);
    }
}
