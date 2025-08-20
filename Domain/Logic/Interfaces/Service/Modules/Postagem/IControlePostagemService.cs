namespace Domain.Logic.Interfaces.Service.Modules.Postagem
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Postagem;
    using Entities.Postagem;

    public interface IControlePostagemService : IBaseService<ControlePostagem>
    {
        ControlePostagem ReceberARSemAnexo(ReceberAR receberAR, UsuarioLogado usuarioLogado);
        ControlePostagem ReceberAR(ReceberAR receberAR, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        ControlePostagem InformarNumeroAR(ControlePostagem controlePostagem, UsuarioLogado usuarioLogado);
        ControlePostagem InformarDevolucaoARRecebido(ReceberAR devolucaoRecebimentoAR, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}