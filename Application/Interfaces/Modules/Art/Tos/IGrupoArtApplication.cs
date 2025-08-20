namespace Application.Interfaces.Modules.Art.Tos
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art.Tos;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Art.TOS;

    public interface IGrupoArtApplication : IBaseApplication<GrupoArt>
    {
        List<VisualizarGrupoArtViewModel> ObtemGrupoArtPorDescricao(string descricao);
        List<VisualizarGrupoArtViewModel> ObterTodosGrupos();
        List<SelectListItem> ObterSelectListItensTodosGrupos();
        List<VisualizarGrupoArtViewModel> ObterSubGrupos(int grupoArtID);
        List<Select2> ObterSelect2SubGruposPorGrupo(int grupoArtID);
        IEnumerable<SelectListItem> ObterNovoGrupoTOSDeParaSelectListItem();
        IEnumerable<Select2> ObterNovoSubGrupoTOSDeParaSelect2(int grupoArtID);
        List<SelectListItem> ObterTodosGruposQueNaoPossuamCodigoDoConfea();
        List<SelectListItem> ObterTodosGruposComCogidoDoConfea();
    }
}