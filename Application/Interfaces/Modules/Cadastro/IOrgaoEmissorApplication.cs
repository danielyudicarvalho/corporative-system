namespace Application.Interfaces.Modules.Cadastro
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Domain.Logic.Entities.Cadastro;
    public interface IOrgaoEmissorApplication : IBaseApplication<OrgaoEmissor>
    {
        IList<SelectListItem> ObterTodos();
    } 
}
