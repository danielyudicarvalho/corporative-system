namespace Data.Logic.Modules.Processo.Administrativo
{
    using Architecture;
    using Context;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

    public class ProcessoAdmTipoPublicacaoRepository : BaseRepositorio<ProcessoAdmTipoPublicacao, ECreaContext>, IProcessoAdmTipoPublicacaoRepository
    {
    }
}