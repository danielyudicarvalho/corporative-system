namespace Application.Logic.Art
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;

    public class NivelOperacaoArtApplication : BaseApplication<NivelOperacaoArt>, INivelOperacaoArtApplication
    {
        private readonly INivelOperacaoArtRepository repository;

        public NivelOperacaoArtApplication(INivelOperacaoArtRepository repository)
        {
            this.repository = repository;
        }
        public IList<SelectListItem> ObterTotdosAtivos()
        {
            return repository.ObterTodosAtivos().OrderBy(x=>x.Descricao).ToList().Select(x => new SelectListItem
                {Text = x.Descricao, Value = x.NivelOperacaoArtID.ToString()}).ToList();
        }
    }
}
