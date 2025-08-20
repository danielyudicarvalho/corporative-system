namespace Application.Interfaces.Modules.Receiturario.Bloco
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario;
    using ViewModel.Receituario.BlocoReceitaAgronomica;

    public interface IBlocoReceitaAgronomicaApplication : IBaseApplication<BlocoReceitaAgronomica>
    {
        bool ExisteRelatorio(int blocoReceitaAgronomicaID, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorio(int blocoReceitaAgronomicaID);
        VisualizarBlocoReceitaAgronomicaViewModel ObterParaVisualizar(int blocoReceitaAgronomicaID, UsuarioLogado usuarioLogado);
        InserirBlocoReceitaAgronomicaViewModel Gerar(InserirBlocoReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}