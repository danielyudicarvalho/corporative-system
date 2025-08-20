namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Entities.Processo.Administrativo.Documento;
    using Architecture;
    using System.Collections.Generic;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;

    public interface IProcessoAdmLogGeracaoPdfService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdmLogGeracaoPdf GerarLog(int processoAdministrativoID, List<int> documentos, UsuarioLogado usuarioLogado);
    }
}