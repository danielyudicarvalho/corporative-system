namespace Application.Interfaces.Modules.Art
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Domain.Logic.Entities.Art;
    public interface INivelOperacaoArtApplication : IBaseApplication<NivelOperacaoArt>
    {
        IList<SelectListItem> ObterTotdosAtivos();
    }
}
