namespace Application.Interfaces.Modules.Postagem
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Postagem;
    using ViewModel.Fiscalizacao.Postagem;
    using ViewModel.Postagem;

    public interface IControlePostagemApplication : IBaseApplication<ControlePostagem>
    {
        ReceberARViewModel ReceberARSemAnexo(ReceberARViewModel viewModel, UsuarioLogado usuarioLogado);
        ReceberARViewModel ReceberAR(ReceberARViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        InformarNumeroARPostagemViewModel InformarNumeroAR(InformarNumeroARPostagemViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}