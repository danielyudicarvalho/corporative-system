using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

namespace Application.Interfaces.Modules.Processo.Administrativo
{
    using Architecture;
    using System.Collections.Generic;
    using ViewModel.Processo.Administrativo;

    public interface ITipoPublicacaoProcessoAdmApplication : IBaseApplication<TipoPublicacaoProcessoAdm>
    {
        List<TipoPublicacaoProcessoAdmViewModel> ObterAtivas();
        List<TipoPublicacaoProcessoAdmViewModel> ObterAtivasQuePossuaVinculoComProcessoAtivo();
    }
}