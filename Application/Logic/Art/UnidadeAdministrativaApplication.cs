namespace Application.Logic.Art
{
    using System.Web.Mvc;
    using System.Collections.Generic;
    using System.Linq;
    using Architecture;
    using Application.Interfaces.Modules.Art;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.ConstantTypes.Art;
    public class UnidadeAdministrativaApplication : BaseApplication<UnidadeAdministrativa>, IUnidadeAdministrativaApplication
    {
        private readonly IUnidadeAdministrativaRepository repository;

        public UnidadeAdministrativaApplication(IUnidadeAdministrativaRepository repository)
        {
            this.repository = repository;
        }

        public IList<Select2> ObterPorTipoAdministracao(int tipoAdministracaoValorID)
        {
            return repository.ObterPorTipoAdministracao(tipoAdministracaoValorID).ToList()
                .Select(x => new Select2(x.UnidadeAdministrativaID, x.Descricao)).ToList();
        }

        public IList<SelectListItem> ObterPorTipoAdministracaoSelectListItem(ETipoAdministracao tipoAdministracaoValorID)
        {
            return repository.ObterPorTipoAdministracao(tipoAdministracaoValorID).ToList()
                .Select(x => new SelectListItem {Value = x.UnidadeAdministrativaID.ToString(), Text = x.Descricao}).ToList();
        }
    }
}
