namespace Application.Logic.Cadastro
{
    using Domain.Logic.Entities;
    using System.Linq;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    public class TituloProfissionalApplication : BaseApplication<TituloProfissional>, ITituloProfissionalApplication
    {
        private readonly ITituloProfissionalRepository repository;
        public TituloProfissionalApplication(ITituloProfissionalRepository repository)
        {
            this.repository = repository;
        }

        public IList<SelectListItem> ObterAtivosSelectListItens()
        {
            return repository.ObterAtvios().ToList().Select(x => new SelectListItem
                {Text = x.TituloMasculino, Value = x.TituloProfissionalID.ToString()}).ToList();
        }

        public IList<Select2> ObterPorNomeSelec2(string nome)
        {
            return repository.ObterAtvios()
                .Where(t => t.TituloMasculino.Contains(nome) || t.TituloFeminino.Contains(nome)).ToList()
                .Select(t => new Select2(t.TituloProfissionalID, t.TituloMasculino)).ToList();
        }
    }
}
