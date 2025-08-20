namespace Domain.Logic.Services.Autenticacao
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Service.Modules.Autenticacao;
    using System;

    public class UsuarioWbsService : BaseService<UsuarioWbs>, IUsuarioWbsService
    {
        private readonly IUsuarioWbsRepository repository;

        public UsuarioWbsService(IUsuarioWbsRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public UsuarioWbs ValidarChaveAcessoEUrl(string chaveAcesso, string url)
        {
            var usuarioWbs = new UsuarioWbs();
            usuarioWbs.EstadoValidoConsulta(chaveAcesso, url);

            if (!usuarioWbs.EhValido) return usuarioWbs;

            usuarioWbs = repository.ObterPorChaveDeAcesso(new Guid(chaveAcesso));
            if (usuarioWbs == null)
            {
                usuarioWbs = new UsuarioWbs();
                usuarioWbs.AdicionarQuebraDeRegra(EMensagemValidacaoUsuarioWbs.Chave_de_Acesso_inválida);
            }
            else
                usuarioWbs.VerificaSePodeRealizarConsulta(url);

            return usuarioWbs;
        }
    }
}