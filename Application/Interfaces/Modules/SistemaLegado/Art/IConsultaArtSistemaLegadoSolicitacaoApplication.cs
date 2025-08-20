namespace Application.Interfaces.Modules.SistemaLegado.Art
{
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Art;

    public interface IConsultaArtSistemaLegadoSolicitacaoApplication
    {
        PesquisaArtViewModel ObterArtsBaixadasParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado);
        PesquisaArtViewModel ObterArtsAtivasParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}