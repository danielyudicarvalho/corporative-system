namespace Domain.Logic.Interfaces.Service.Modules.Art
{
    using Architecture;
    using Entities.Art.Cub;
    using Entities.Autenticacao;
    using System.Collections.Generic;

    public interface ICubAtividadeTipoObraServicoArtService : IBaseService<CubAtividadeTipoObraServicoArt>
    {
        CubAtividadeTipoObraServicoArt InserirLista(List<CubAtividadeTipoObraServicoArt> lista, UsuarioLogado usuarioLogado);
        CubAtividadeTipoObraServicoArt Cancelar(int id, UsuarioLogado usuarioLogado);
    }
}