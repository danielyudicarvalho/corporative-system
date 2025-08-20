namespace Domain.Logic.Interfaces.Service.Modules.Art.Tos
{
    using Architecture;
    using Entities.Art.Tos;
    using Entities.Autenticacao;

    public interface IDeParaTipoObraServicoArtService : IBaseService<TipoObraServicoArt>
    {
        TipoObraServicoArt Informar(int tipoObraServicoID, int novoTipoObraServicoID, UsuarioLogado usuarioLogado);
        TipoObraServicoArt CancelarDePara(int tipoObraServicoArtID, UsuarioLogado usuarioLogado);
    }
}
