namespace Application.Logic.Receiturario
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Receiturario;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;

    public class LocalDescarteEmbalagemApplication : BaseApplication<LocalDescarteEmbalagem>, ILocalDescarteEmbalagemApplication
    {
        private readonly ILocalDescarteEmbalagemRepository repository;

        public LocalDescarteEmbalagemApplication(ILocalDescarteEmbalagemRepository repository)
        {
            this.repository = repository;
        }

        public List<SelectListItem> ObterTodosAtivos()
        {
            return repository.ObterTodosAtivos().ToList().Select(x => new SelectListItem
                {Text = x.Nome, Value = x.LocalDescarteEmbalagemID.ToString()}).ToList();
        }
    }
}
