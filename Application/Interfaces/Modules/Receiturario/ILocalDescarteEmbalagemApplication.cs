namespace Application.Interfaces.Modules.Receiturario
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Domain.Logic.Entities.Receituario;
    public interface ILocalDescarteEmbalagemApplication : IBaseApplication<LocalDescarteEmbalagem>
    {
        List<SelectListItem> ObterTodosAtivos();
    }
}
