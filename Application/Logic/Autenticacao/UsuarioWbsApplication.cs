namespace Application.Logic.Autenticacao
{
    using Architecture;
    using Interfaces.Modules.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::AutoMapper;
    using ViewModel.Autenticacao.Usuario;

    public class UsuarioWbsApplication : BaseApplication<UsuarioWbs>, IUsuarioWbsApplication
    {
        private readonly IUsuarioWbsService service;

        public UsuarioWbsApplication(IUsuarioWbsService service)
        {
            this.service = service;
        }

        public UsuarioWbsViewModel ValidarChaveAcessoEUrl(string chaveAcesso, string url)
        {
            var usuarioWbs = service.ValidarChaveAcessoEUrl(chaveAcesso, url);

            var usuarioWbsViewModel = Mapper.Map<UsuarioWbsViewModel>(usuarioWbs);
            usuarioWbsViewModel.EhValido = usuarioWbs.EhValido;
            usuarioWbsViewModel.AdicionarMensagens(usuarioWbs.ObterMensagens());
            return usuarioWbsViewModel;
        }
    }
}