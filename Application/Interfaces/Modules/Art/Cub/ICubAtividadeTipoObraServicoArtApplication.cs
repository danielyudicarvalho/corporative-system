using Application.Interfaces.Architecture;
using Application.ViewModel.Art.Cub;
using Domain.Logic.Entities.Art.Cub;
using Domain.Logic.Entities.Autenticacao;
using System.Collections.Generic;

namespace Application.Interfaces.Modules.Art.Cub
{
    public interface ICubAtividadeTipoObraServicoArtApplication : IBaseApplication<CubAtividadeTipoObraServicoArt>
    {
        CubAtividadeTipoObraServicoArt ObterCubAtividadeTipoObraServicoArtAtivo(int atividadeArtID, int tipoObraServicoID, int? tipoObraServicoComplementoID);
        List<CubAtividadeTipoObraServicoArtViewModel> ObterAssociadosAtivosPorAtividadeArt(int atividadeArtID);
        AssociarCubAtividadeTipoObraServicoArtViewModel MontarAssociassao(int atividadeArtID, int subGrupoArtID);
        void Inserir(List<CubAtividadeTipoObraServicoArtViewModel> listaViewModels, UsuarioLogado usuarioLogado);
        void Cancelar(int id, UsuarioLogado usuarioLogado);
    }
}
