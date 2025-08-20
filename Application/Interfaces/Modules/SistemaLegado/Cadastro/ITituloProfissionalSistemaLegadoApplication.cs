namespace Application.Interfaces.Modules.SistemaLegado.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface ITituloProfissionalSistemaLegadoApplication : IBaseApplication<TituloProfissionalSistemaLegado>
    {
        List<SelectListItem> ObterTodosSelectListItem();
    }
}