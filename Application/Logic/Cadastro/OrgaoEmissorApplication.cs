namespace Application.Logic.Cadastro
{
    using Architecture;
    using Application.Interfaces.Modules.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Linq;
    public class OrgaoEmissorApplication : BaseApplication<OrgaoEmissor>, IOrgaoEmissorApplication
    {
        private readonly IOrgaoEmissorRepository repository;

        public OrgaoEmissorApplication(IOrgaoEmissorRepository repository)
        {
            this.repository = repository;
        }
        public IList<SelectListItem> ObterTodos()
        {
            return repository.ObterTodos().ToList()
                .Select(o => new SelectListItem {Text = o.SiglaNome, Value = o.OrgaoEmissorID.ToString()}).ToList();
        }
    }
}
