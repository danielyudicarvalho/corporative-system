namespace Application.Logic.Art
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Art.Visualizar;

    public class UnidadeAtividadeArtApplication : BaseApplication<UnidadeAtividadeArt>, IUnidadeAtividadeArtApplication
    {
        private readonly IUnidadeAtividadeArtRepository _repository;

        public UnidadeAtividadeArtApplication(IUnidadeAtividadeArtRepository repository)
        {
            _repository = repository;
        }

        public IList<SelectListItem> ObterUnidadesArtPorTipo(ETipoArt tipoArt)
        {
            return _repository.ObterUnidadesArtPorTipo(tipoArt).OrderBy(x => x.Descricao).ToList().Select(x => new SelectListItem { Text = x.Descricao, Value = x.UnidadeAtividadeArtID.ToString() }).ToList();
        }

        public IList<UnidadeAtividadeArtViewModel> ObterUnidadesAtivas()
        {
            return Mapper.Map<IList<UnidadeAtividadeArtViewModel>>(_repository.ObterUnidadesAtivas().OrderBy(x => x.Descricao));
        }
    }
}