namespace Application.Interfaces.Modules.Postagem.DiarioOficial
{
    using Application.Interfaces.Architecture;
    using Application.ViewModel.Postagem.DiarioOficial;
    using Application.ViewModel.Postagem.DiarioOficial.Visualizar;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Postagem;
    public interface IPublicacaoDiarioOficialApplication : IBaseApplication<PublicacaoDiarioOficial>
    {
        InserirPublicacaoDiarioOficialViewModel Inserir(InserirPublicacaoDiarioOficialViewModel viewModel, string nomeBancoArquivo, UsuarioLogado usuarioLogado);
        VisualizarPublicacaoDiarioOficialViewModel ObterParaVisualizar(int publicacaoDiarioOficialID);
        VincularAIPublicacaoDiarioOficialViewModel ObterParaVincularAI(int publicacaoDiarioOficialID);
        VincularAIPublicacaoDiarioOficialViewModel VincularAutoInfracao(VincularAIPublicacaoDiarioOficialViewModel viewModel, UsuarioLogado usuarioLogado); 
    }
}
