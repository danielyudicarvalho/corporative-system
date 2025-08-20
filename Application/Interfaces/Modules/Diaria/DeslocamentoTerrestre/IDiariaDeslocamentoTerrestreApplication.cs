namespace Application.Interfaces.Modules.Diaria.DeslocamentoTerrestre
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using ViewModel.Diaria.DeslocamentoTerrestre;
    using ViewModel.Diaria.DeslocamentoTerrestre.Visualizar;

    public interface IDiariaDeslocamentoTerrestreApplication : IBaseApplication<DiariaDeslocamentoTerrestre>
    {
        InserirDiariaDeslocamentoTerrestreViewModel Inserir(InserirDiariaDeslocamentoTerrestreViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDiariaDeslocamentoTerrestreViewModel ObterParaVisualizar(int diariaDeslocamentoTerrestreID);
        VisualizarDiariaDeslocamentoTerrestreViewModel Ativar(int diariaDeslocamentoTerrestreID, UsuarioLogado usuarioLogado);
        VisualizarDiariaDeslocamentoTerrestreViewModel Cancelar(int diariaDeslocamentoTerrestreID, UsuarioLogado usuarioLogado);
        int? ObterDistancia(int municipioOrigemID, int municipioDestinoID);
    }
}