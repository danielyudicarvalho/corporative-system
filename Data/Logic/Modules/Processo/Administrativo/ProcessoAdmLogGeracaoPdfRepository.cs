namespace Data.Logic.Modules.Processo.Administrativo
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;

    public class ProcessoAdmLogGeracaoPdfRepository : BaseRepositorio<ProcessoAdmLogGeracaoPdf, ECreaContext>, IProcessoAdmLogGeracaoPdfRepository
    {
    }
}