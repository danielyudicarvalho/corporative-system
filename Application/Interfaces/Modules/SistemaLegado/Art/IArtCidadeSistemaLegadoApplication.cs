namespace Application.Interfaces.Modules.SistemaLegado.Art
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Galera;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface IArtCidadeSistemaLegadoApplication : IBaseApplication<ArtCidadeSistemaLegado>
    {
        List<Select2> ObterMunicipiosSelect2PorUF(EUF uf);
        List<SelectListItem> ObterMunicipiosSelectListItemPorUF(EUF uf);
    }
}