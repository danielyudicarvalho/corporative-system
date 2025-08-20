namespace Application.Logic.Art.Tos
{
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes.Art;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    using global::AutoMapper;
    using Interfaces.Modules.Art.Tos;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Art.TOS;
    public class TipoObraServicoArtApplication : BaseApplication<TipoObraServicoArt>, ITipoObraServicoArtApplication
    {
        private readonly ITipoObraServicoArtRepository _repository;

        public TipoObraServicoArtApplication(ITipoObraServicoArtRepository repository)
        {
            _repository = repository;
        }

        public List<VisualizarTipoObraServicoArtViewModel> ObtemTipoObraServicoArtPorDescricao(string descricao)
        {
            return Mapper.Map<List<VisualizarTipoObraServicoArtViewModel>>(_repository.ObtemTipoObraServicoArtPorDescricao(descricao));
        }

        public VisualizarTipoObraServicoArtViewModel ObterPorTipo(int tipoObraServicoArtID)
        {
            return Mapper.Map<VisualizarTipoObraServicoArtViewModel>(_repository.ObterPorTipo(tipoObraServicoArtID));
        }

        public List<VisualizarTipoObraServicoArtViewModel> ObterTodosTiposObraServicoPorGrupo(int grupoArtID)
        {
            return Mapper.Map<List<VisualizarTipoObraServicoArtViewModel>>(_repository.ObterTodosTiposObraServicoPorGrupo(grupoArtID));
        }

        public List<VisualizarTipoObraServicoArtViewModel> ObterTodosComplementosPorTipo(int tipoObraServicoArtID)
        {
            return Mapper.Map<List<VisualizarTipoObraServicoArtViewModel>>(_repository.ObterTodosComplementosPorTipo(tipoObraServicoArtID));
        }

        public IEnumerable<Select2> ObterGrupoSubGrupoObraServicoComplementoAtividade(Select2Query param)
        {
            var retorno = Enumerable.Empty<Select2>();
            if (!string.IsNullOrWhiteSpace(param?.q))
            {
                param.q = param.q.RemoveMascara().RemoveAcentos();
                retorno = _repository.ObterTodosNaoComplementares().Where(x => x.GrupoArt.GrupoArtPai.Descricao.ToLower().Contains(param.q.ToLower())
                                                                                              || x.GrupoArt.Descricao.ToLower().Contains(param.q.ToLower()) || x.Descricao.ToLower().Contains(param.q.ToLower())).AsEnumerable().Select(x => new Select2
                                                                                              {
                                                                                                  id = x.TipoObraServicoArtID,
                                                                                                  text = $"{x.GrupoArt.GrupoArtPai.Descricao} => {x.GrupoArt.Descricao} => {x.Descricao}"
                                                                                              });
                retorno = retorno.Union(_repository.ObterTodosComplementares().Where(x => x.GrupoArt.GrupoArtPai.Descricao.ToLower().Contains(param.q.ToLower())
                                                                                                         || x.GrupoArt.Descricao.ToLower().Contains(param.q.ToLower()) || x.Descricao.ToLower().Contains(param.q.ToLower())
                                                                                                         || x.TipoObraServicoArtPai.Descricao.ToLower().Contains(param.q.ToLower())).AsEnumerable().Select(x => new Select2
                                                                                                         {
                                                                                                             id = x.TipoObraServicoArtID,
                                                                                                             text = $"{x.TipoObraServicoArtPai.GrupoArt.GrupoArtPai.Descricao} => {x.TipoObraServicoArtPai.GrupoArt.Descricao} => {x.TipoObraServicoArtPai.Descricao} => {x.Descricao}"
                                                                                                         }));
            }

            return retorno;
        }

        public IEnumerable<Select2> ObterObraServicoOuComplementoTOSVigenteDeParaSelect2(Select2Query select2Query)
        {
            return _repository.ObterObraServicoOuComplementoTOSVigenteDeParaSelect2(select2Query).AsEnumerable().Select(x => new Select2 { id = x.TipoObraServicoArtID, text = x.ObterObraServicoComplementoAtividade() }).Distinct();
        }

        public IEnumerable<Select2> ObterNovaObraServicoOuComplementoTOSDeParaSelect2(Select2Query select2Query)
        {
            return _repository.ObterNovaObraServicoOuComplementoTOSDeParaSelect2(select2Query).AsEnumerable().Select(x => new Select2 { id = x.TipoObraServicoArtID, text = x.ObterObraServicoComplementoAtividade() });
        }

        public List<SelectListItem> ObterTodosTiposObraServicoPorGrupoQueAindaNaoPossuamDePara(int grupoArtID, bool utilizadoEmART)
        {
            var lista = _repository.ObterTodosTiposObraServicoPorGrupoQueAindaNaoPossuamDePara(grupoArtID, utilizadoEmART).Distinct().ToList();

            return lista.Select(x=> new SelectListItem {Text = x.ObterGrupoSubGrupoObraServicoComplementoAtividade(),Value = x.TipoObraServicoArtID.ToString()}).OrderBy(u => u.Text).Distinct().ToList();
        }

        public List<Select2> ObterTodosTiposObraServicoPorGrupoComCogidoDoConfeaSelect2(int grupoArtID)
        {
            return _repository.ObterTodosTiposObraServicoPorGrupoComCogidoDoConfea(grupoArtID).ToList()
                .Select(x => new Select2(x.TipoObraServicoArtID.ToString(), x.ObterDescricaoCompleta())).OrderBy(u => u.text).ToList();
        }

        public IList<Select2> ObterTodosAtivosPorAtividadeTipoArt(int atividadeArtID, ETipoArt tipoArt)
        {
            return _repository.ObterAtivasPorAtividadeTipoArt(atividadeArtID,tipoArt).ToList()
                .Select(x => new Select2(x.TipoObraServicoArtID.ToString(), x.ObterGrupoSubGrupoObraServicoComplementoAtividade())).OrderBy(u => u.text).ToList();
        }
    }
}