namespace Application.Logic.Art.Tos
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    using global::AutoMapper;
    using Interfaces.Modules.Art.Tos;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Art.TOS;

    public class GrupoArtApplication : BaseApplication<GrupoArt>, IGrupoArtApplication
    {
        private readonly IGrupoArtRepository _repository;

        public GrupoArtApplication(IGrupoArtRepository repository)
        {
            _repository = repository;
        }

        public List<VisualizarGrupoArtViewModel> ObtemGrupoArtPorDescricao(string descricao)
        {
            return Mapper.Map<List<VisualizarGrupoArtViewModel>>(_repository.ObtemGrupoArtPorDescricao(descricao));
        }

        public List<VisualizarGrupoArtViewModel> ObterTodosGrupos()
        {
            return Mapper.Map<List<VisualizarGrupoArtViewModel>>(_repository.ObterTodosGrupos());
        }

        public List<SelectListItem> ObterSelectListItensTodosGrupos()
        {
            return _repository.ObterTodosGrupos().AsEnumerable().Select(x => new SelectListItem { Text = x.Descricao, Value = x.GrupoArtID.ToString() }).ToList();
        }

        public List<VisualizarGrupoArtViewModel> ObterSubGrupos(int grupoArtID)
        {
            return Mapper.Map<List<VisualizarGrupoArtViewModel>>(_repository.ObterSubGrupos(grupoArtID));
        }

        public List<Select2> ObterSelect2SubGruposPorGrupo(int grupoArtID)
        {
            return _repository.ObterSubGrupos(grupoArtID).AsEnumerable().Select(x => new Select2 { id = x.GrupoArtID, text = x.Descricao }).ToList();
        }

        public IEnumerable<SelectListItem> ObterNovoGrupoTOSDeParaSelectListItem()
        {
            return _repository.ObterNovoGrupoTOSDePara().AsEnumerable().Select(x => new SelectListItem { Value = x.GrupoArtID.ToString(), Text = x.Descricao });
        }

        public IEnumerable<Select2> ObterNovoSubGrupoTOSDeParaSelect2(int grupoArtID)
        {
            return _repository.ObterNovoSubGrupoTOSDePara(grupoArtID).AsEnumerable().Select(x => new Select2 { id = x.GrupoArtID, text = x.Descricao });
        }

        public List<SelectListItem> ObterTodosGruposQueNaoPossuamCodigoDoConfea()
        {
            return _repository.ObterTodosGruposQueNaoPossuamCodigoDoConfea().ToList().Select(x => new SelectListItem { Text = x.ObterDescricaoCompleta(), Value = x.GrupoArtID.ToString() }).OrderBy(x=>x.Text).ToList();
        }

        public List<SelectListItem> ObterTodosGruposComCogidoDoConfea()
        {
            return _repository.ObterTodosGruposComCogidoDoConfea().ToList().Select(x => new SelectListItem { Text = x.ObterDescricaoCompleta(), Value = x.GrupoArtID.ToString() }).OrderBy(x => x.Text).ToList();
        }
    }
}