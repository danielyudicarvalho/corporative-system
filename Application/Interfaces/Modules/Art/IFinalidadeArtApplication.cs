namespace Application.Interfaces.Modules.Art
{
    using Architecture;
    using Domain.Logic.Entities.Art;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface IFinalidadeArtApplication : IBaseApplication<FinalidadeArt>
    {
        List<SelectListItem> ObterFinalidadesAtivasSelectList();
    }
}