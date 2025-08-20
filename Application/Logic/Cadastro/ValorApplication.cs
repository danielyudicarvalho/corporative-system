namespace Application.Logic.Cadastro
{
    using System.Linq;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;

    public class ValorApplication : BaseApplication<Valor>, IValorApplication
    {
        private readonly IValorRepository repository;

        public ValorApplication(IValorRepository repository)
        {
            this.repository = repository;
        }

        public IList<SelectListItem> ObterPorTipo(ETipo tipo)
        {
            return repository.ObterPorTipo(tipo).ToList()
                .Select(x => new SelectListItem {Text = x.Descricao, Value = x.ValorID.ToString()}).ToList();
        }
    }
}
