namespace Domain.Logic.Interfaces.Service.Modules.Administracao
{
    using Domain.Logic.ConstantTypes.Administracao;
    using Architecture;
    using Entities.Administracao.Notificacao;
    using Entities.Autenticacao;

    public interface INotificacaoService : IBaseService<Notificacao>
    {
        Notificacao Inserir(Notificacao notificacao, UsuarioLogado usuarioLogado);
        Notificacao Inserir(ETipoConfiguracaoNotificacao tipoConfiguracao, Notificacao notificacao, UsuarioLogado usuarioLogado);
    }
}