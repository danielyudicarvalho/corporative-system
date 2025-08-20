namespace Application.Logic.Art.Tos
{
    using Architecture;
    using Application.Interfaces.Modules.Art.Tos;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Art.Tos;

    public class DeParaTipoObraServicoArtApplication : BaseApplication<TipoObraServicoArt>, IDeParaTipoObraServicoArtApplication
    {
        private IDeParaTipoObraServicoArtService service;

        public DeParaTipoObraServicoArtApplication(IDeParaTipoObraServicoArtService service)
        {
            this.service = service;
        }

        public void Informar(int tipoObraServicoID, int novoTipoObraServicoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Informar(tipoObraServicoID, novoTipoObraServicoID, usuarioLogado);
        }

        public void CancelarDePara(int tipoObraServicoArtID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.CancelarDePara(tipoObraServicoArtID, usuarioLogado);
        }
    }
}
