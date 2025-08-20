namespace Domain.Logic.Interfaces.Service.Modules.Administracao
{
    using Architecture;
    using Entities.Administracao;
    using Entities.Autenticacao;

    public interface IVersaoService : IBaseService<Versao>
    {
        void Inserir(Versao versao, string nomeBanco, UsuarioLogado usuarioLogado);
        void Editar(Versao entidade, UsuarioLogado usuarioLogado);
        void AtivaInativa(Versao entidade, UsuarioLogado usuarioLogado);
        bool AplicativoPodeTransmitir(string versao);
        bool AplicativoPodeSincronizar(string versao);
    }
}