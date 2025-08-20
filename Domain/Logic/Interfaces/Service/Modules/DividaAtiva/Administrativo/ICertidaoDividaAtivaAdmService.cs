namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.DividaAtiva;

    public interface ICertidaoDividaAtivaAdmService : IBaseService<DividaAtiva>
    {
        DividaAtiva CarregarMemoriaDeCalculoGeracao(int dividaAtivaID, UsuarioLogado usuarioLogado);
        DividaAtiva Gerar(int dividaAtivaID, int usuarioAssinaturaID, UsuarioLogado usuarioLogado);
        DividaAtiva InformarAnexo(int dividaAtivaID, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        DividaAtiva PodeInformarAnexo(int dividaAtivaID);
        DividaAtiva Cancelar(int dividaAtivaID, UsuarioLogado usuarioLogado);
    }
}