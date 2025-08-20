namespace Application.Interfaces.Modules.Art.Tos
{
    using Domain.Logic.ConstantTypes.Art;
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art.Tos;
    using System.Collections.Generic;
    using ViewModel.Art.TOS;
    using System.Web.Mvc;
    public interface ITipoObraServicoArtApplication : IBaseApplication<TipoObraServicoArt>
    {
        List<VisualizarTipoObraServicoArtViewModel> ObtemTipoObraServicoArtPorDescricao(string descricao);
        VisualizarTipoObraServicoArtViewModel ObterPorTipo(int tipoObraServicoArtID);
        List<VisualizarTipoObraServicoArtViewModel> ObterTodosTiposObraServicoPorGrupo(int grupoArtID);
        List<VisualizarTipoObraServicoArtViewModel> ObterTodosComplementosPorTipo(int tipoObraServicoArtID);
        IEnumerable<Select2> ObterGrupoSubGrupoObraServicoComplementoAtividade(Select2Query param);
        IEnumerable<Select2> ObterObraServicoOuComplementoTOSVigenteDeParaSelect2(Select2Query select2Query);
        IEnumerable<Select2> ObterNovaObraServicoOuComplementoTOSDeParaSelect2(Select2Query select2Query);
        List<SelectListItem> ObterTodosTiposObraServicoPorGrupoQueAindaNaoPossuamDePara(int grupoArtID, bool utilizadoEmART);
        List<Select2> ObterTodosTiposObraServicoPorGrupoComCogidoDoConfeaSelect2(int grupoArtID);
        IList<Select2> ObterTodosAtivosPorAtividadeTipoArt(int atividadeArtID, ETipoArt tipoArt);
    }
}