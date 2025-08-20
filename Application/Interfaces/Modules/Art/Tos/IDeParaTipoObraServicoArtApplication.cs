namespace Application.Interfaces.Modules.Art.Tos
{
    using Architecture;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Entities.Autenticacao;

    public interface IDeParaTipoObraServicoArtApplication : IBaseApplication<TipoObraServicoArt>
    {
        void Informar(int tipoObraServicoID, int novoTipoObraServicoID, UsuarioLogado usuarioLogado);
        void CancelarDePara(int tipoObraServicoArtID, UsuarioLogado usuarioLogado);
    }
}