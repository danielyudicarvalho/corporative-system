namespace Application.Interfaces.Modules.SistemaLegado.Art
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface IArtEntidadeSistemaLegadoApplication : IBaseApplication<ArtEntidadeSistemaLegado>
    {
        List<SelectListItem> ObterEntidadesSelectList();
    }
}