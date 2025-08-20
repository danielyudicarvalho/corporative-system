namespace Repository.Logic.Modules.Galera
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera;
    using IGalera;

    public class EmpresaGaleraRepository : RepositorioGenerico<EmpresaSistemaLegado, GaleraInformaticaaContext>, IEmpresaGaleraRepository
    {
    }
}