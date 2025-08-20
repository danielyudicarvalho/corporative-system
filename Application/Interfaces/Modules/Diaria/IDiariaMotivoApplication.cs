namespace Application.Interfaces.Modules.Diaria
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Domain.Logic.Entities;

    public interface IDiariaMotivoApplication : IBaseApplication<DiariaMotivo>
    {
        List<SelectListItem> ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo tipo);

        List<Select2> ObterPorTipoEValorID(ETipoDiariaMotivo tipo, int valorID);
    }
}