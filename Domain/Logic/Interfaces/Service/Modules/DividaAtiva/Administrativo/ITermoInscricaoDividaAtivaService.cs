namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Architecture;
    public interface ITermoInscricaoDividaAtivaService : IBaseService<DividaAtiva>
    {
        DividaAtiva ObterParaGerarTermo(int dividaAtivaID);

        DividaAtiva Gerar(int dividaAtivaID, DividaAtivaTermoInscricao notificacao, UsuarioLogado usuarioLogado);

        DividaAtiva InformarAnexo(int dividaAtivaID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado);

        DividaAtiva CancelarTermo(int dividaAtivaID, UsuarioLogado usuarioLogado);
    }
}
