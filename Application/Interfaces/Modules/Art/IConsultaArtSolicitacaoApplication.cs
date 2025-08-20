namespace Application.Interfaces.Modules.Art
{
    using Application.ViewModel.Art;
    using Domain.Logic.Entities.Autenticacao;

    public interface IConsultaArtSolicitacaoApplication 
    {
        PesquisaArtViewModel ObterArtsBaixadasComSistemaLegadoParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado);

        PesquisaArtViewModel ObterArtsAtivasComSistemaLegadoParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado);

        PesquisaArtViewModel ObterArtsConcluidasAposterioriParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}
