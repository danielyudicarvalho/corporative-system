using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

namespace Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo
{
    using Architecture;
    using System.Linq;

    public interface ITipoPublicacaoProcessoAdmRepository : IBaseRepositorio<TipoPublicacaoProcessoAdm>
    {
        IQueryable<TipoPublicacaoProcessoAdm> ObterAtivas();
        IQueryable<TipoPublicacaoProcessoAdm> ObterAtivasQuePossuaVinculoComProcessoAtivo();
    }
}