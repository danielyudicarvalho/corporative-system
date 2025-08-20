namespace Application.Interfaces.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using ViewModel.Cadastro.RenovacaoTerco;

    public interface IProfissionalTituloRenovacaoTercoApplication : IBaseApplication<ProfissionalTituloRenovacaoTerco>
    {
        void Inserir(CargaProfissionalTituloRenovacaoTercoViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}