namespace Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo
{
    using Entities.Processo.Administrativo.Documento;
    using Architecture;
    using System.Linq;
    using System.Collections.Generic;

    public interface IProcessoAdmDocumentoCienciaRepository : IBaseRepositorio<ProcessoAdmDocumentoCiencia>
    {
        IQueryable<ProcessoAdmDocumentoCiencia> ObterDocumentosPendentesDeVisto(int usuarioID, List<int> areas);
    }
}