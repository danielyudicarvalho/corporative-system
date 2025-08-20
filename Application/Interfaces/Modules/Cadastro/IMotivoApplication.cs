namespace Application.Interfaces.Modules.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface IMotivoApplication : IBaseApplication<Motivo>
    {
        List<SelectListItem> ObterAtivosPorTipoSelectListItem(ETipoMotivo tipo);
        List<SelectListItem> ObterAtivosPorTipoEValorIDSelectListItem(ETipoMotivo tipo, int valorID);
        List<Select2> ObterPorTipoEValorID(ETipoMotivo tipo, int valorID);
    }
}