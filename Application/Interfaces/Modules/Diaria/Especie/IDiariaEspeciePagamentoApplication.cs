namespace Application.Interfaces.Modules.Diaria.Especie
{
    using Application.ViewModel.Diaria.Especie;
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Domain.Logic.Entities.Diaria.EspeciePagamento;
    public interface IDiariaEspeciePagamentoApplication : IBaseApplication<DiariaEspeciePagamento>
    {
        DiariaEspeciePagamentoViewModel Inserir(DiariaEspeciePagamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDiariaEspeciePagamentoViewModel ObterParaVisualizar(int id);
        DiariaEspeciePagamentoViewModel Ativar(int id, UsuarioLogado usuarioLogado);
        DiariaEspeciePagamentoViewModel Cancelar(int id, UsuarioLogado usuarioLogado);
    }
}
