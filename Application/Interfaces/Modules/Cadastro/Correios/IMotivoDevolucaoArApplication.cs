namespace Application.Interfaces.Modules.Cadastro.Correios
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro.Correios;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface IMotivoDevolucaoArApplication : IBaseApplication<MotivoDevolucaoAR>
    {
        List<SelectListItem> ObterMotivosSelectListItem();
        List<SelectListItem> ObterMotivosUtilizadosEmAutoInfracaoSelectListItem();
        List<SelectListItem> ObterMotivosUtilizadosEmProcessoAdmPostagemSelectListItem();
    }
}