namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Diaria;

    public interface IDiariaAutorizadorService : IBaseService<DiariaAutorizador>
    {
        DiariaAutorizador Inserir(DiariaAutorizador autorizador, UsuarioLogado usuarioLogado);

        DiariaAutorizador VerificaSeUsuarioLogadoPodeAutorizarDiaria(UsuarioLogado usuarioLogado);
    }
}