namespace Application.Logic.Art.Cub
{
    using Architecture;
    using Domain.Logic.Entities.Art.Cub;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Cub;
    using Domain.Logic.Interfaces.Service.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art.Cub;
    using Interfaces.Modules.Art.Tos;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Art.Cub;

    public class CubAtividadeTipoObraServicoArtApplication : BaseApplication<CubAtividadeTipoObraServicoArt>, ICubAtividadeTipoObraServicoArtApplication
    {
        private readonly ICubAtividadeTipoObraServicoArtService _service;
        private readonly ICubAtividadeTipoObraServicoArtRepository _repository;
        private readonly ITipoObraServicoArtApplication _tipoObraServicoArtApp;

        public CubAtividadeTipoObraServicoArtApplication(ICubAtividadeTipoObraServicoArtRepository repository, ITipoObraServicoArtApplication tipoObraServicoArtApp, ICubAtividadeTipoObraServicoArtService service)
        {
            _repository = repository;
            _tipoObraServicoArtApp = tipoObraServicoArtApp;
            _service = service;
        }

        public CubAtividadeTipoObraServicoArt ObterCubAtividadeTipoObraServicoArtAtivo(int atividadeArtID, int tipoObraServicoID,
            int? tipoObraServicoComplementoID)
        {
            return _repository.ObterCubAtividadeTipoObraServicoArtAtivo(atividadeArtID, tipoObraServicoID, tipoObraServicoComplementoID);
        }

        public List<CubAtividadeTipoObraServicoArtViewModel> ObterAssociadosAtivosPorAtividadeArt(int atividadeArtID)
        {
            return Mapper.Map<List<CubAtividadeTipoObraServicoArtViewModel>>(_repository.ObterAssociadosAtivosPorAtividadeArt(atividadeArtID));
        }
        public AssociarCubAtividadeTipoObraServicoArtViewModel MontarAssociassao(int atividadeArtID, int subGrupoArtID)
        {
            var viewModel = new AssociarCubAtividadeTipoObraServicoArtViewModel();

            var associassoes = _repository.ObterAssociadosAtivosPorAtividadeArt(atividadeArtID);

            foreach (var tipoObraServico in _tipoObraServicoArtApp.ObterTodosTiposObraServicoPorGrupo(subGrupoArtID))
            {
                var complementos = _tipoObraServicoArtApp.ObterTodosComplementosPorTipo(tipoObraServico.TipoObraServicoArtID);

                if (complementos.Any())
                {
                    foreach (var item in complementos)
                    {

                        if (associassoes.Any(x => x.TipoObraServicoComplementoArtID == item.TipoObraServicoArtID)) continue;

                        viewModel.NovosAssociar.Add(new CubAtividadeTipoObraServicoArtViewModel
                        {
                            AtividadeArtID = atividadeArtID,
                            TipoObraServicoArt = tipoObraServico,
                            TipoObraServicoArtID = tipoObraServico.TipoObraServicoArtID,
                            TipoObraServicoArtComplemento = item,
                            TipoObraServicoComplementoArtID = item.TipoObraServicoArtID
                        });
                    }
                }
                else
                {
                    if (associassoes.Any(x => x.TipoObraServicoArtID == tipoObraServico.TipoObraServicoArtID)) continue;

                    viewModel.NovosAssociar.Add(new CubAtividadeTipoObraServicoArtViewModel { TipoObraServicoArt = tipoObraServico, TipoObraServicoArtID = tipoObraServico.TipoObraServicoArtID, AtividadeArtID = atividadeArtID });
                }

            }

            return viewModel;
        }

        public void Inserir(List<CubAtividadeTipoObraServicoArtViewModel> listaViewModels, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirLista(Mapper.Map<List<CubAtividadeTipoObraServicoArt>>(listaViewModels.Where(x => x.Selecionado)), usuarioLogado);
        }

        public void Cancelar(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(id, usuarioLogado);
        }
    }
}