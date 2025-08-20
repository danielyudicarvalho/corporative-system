namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Architecture;
    public interface INotificacaoInscricaoDividaAtivaService : IBaseService<DividaAtiva>
    {
        DividaAtiva ObterParaGerarNotificacaoInscricao(int dividaAtivaID);

        DividaAtiva GerarNotificacaoInscricao(int dividaAtivaID, DividaAtivaNotificacaoInscricao notificacao, UsuarioLogado usuarioLogado);

        DividaAtiva CancelarNotificacaoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado);

        DividaAtiva InformarAnexoECriarVinculoDePostagem(int dividaAtivaID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado);
    }
}
