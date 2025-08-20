namespace Domain.Logic.Interfaces.Service.Modules.Autenticacao
{
    using Entities.Autenticacao;
    using Architecture;

    public interface IUsuarioWbsService : IBaseService<UsuarioWbs>
    {
        UsuarioWbs ValidarChaveAcessoEUrl(string chaveAcesso, string url);
    }
}