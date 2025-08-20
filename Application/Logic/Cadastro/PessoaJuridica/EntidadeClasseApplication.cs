namespace Application.Logic.Cadastro.PessoaJuridica
{
    using System.Linq;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    public class EntidadeClasseApplication : BaseApplication<EntidadeClasse>, IEntidadeClasseApplication
    {
        private readonly IEntidadeClasseRepository repository;

        public EntidadeClasseApplication(IEntidadeClasseRepository repository)
        {
            this.repository = repository;
        }

        public IList<SelectListItem> ObterTodasAtivas()
        {
            return repository.ObterTodasAtivas().ToList().Select(pj => new SelectListItem {Value = pj.PessoaID.ToString(), Text = $"{pj.RazaoSocial} ({pj.Nome})"}).ToList();
        }
    }
}
