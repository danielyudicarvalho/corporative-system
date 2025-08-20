namespace Application.Logic.Art
{
    using Architecture;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Interfaces.Modules.Art;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class FinalidadeArtApplication : BaseApplication<FinalidadeArt>, IFinalidadeArtApplication
    {
        private readonly IFinalidadeArtRepository _repository;

        public FinalidadeArtApplication(IFinalidadeArtRepository repository)
        {
            _repository = repository;
        }

        public List<SelectListItem> ObterFinalidadesAtivasSelectList()
        {
            return _repository.ObterFinalidadesAtivas().Select(f => new SelectListItem { Text = f.Descricao, Value = f.FinalidadeArtID.ToString() }).ToList();
        }
    }
}