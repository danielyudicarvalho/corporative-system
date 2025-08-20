namespace Application.Interfaces.Modules.Receiturario
{
    using Domain.Architecture;
    using ViewModel.Receituario.Visualizar;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario;
    using ViewModel.Receituario;
    public interface IReceitaAgronomicaApplication : IBaseApplication<ReceitaAgronomica>
    {
        void Obter(int receitaAgronomicaID);
        VisualizarReceitaAgronomicaViewModel ObterPorNumeroValidandoSeEstaAtiva(string numero);
        CancelarReceitaAgronomicaViewModel Cancelar(CancelarReceitaAgronomicaViewModel viewModel,UsuarioLogado usuarioLogado);
        VisualizarReceitaAgronomicaViewModel ObterParaVisualizar(int receitaAgronomicaID, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioArt(int receitaAgronomicaID);
    }
}