namespace Repository.Logic.Modules.Galera
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera;
    using IGalera;

    public class DiagnosticoGaleraRepository : RepositorioGenerico<DiagnosticoGaleraPoco, GaleraInformaticaaContext>, IDiagnosticoGaleraRepository
    {
    }
}