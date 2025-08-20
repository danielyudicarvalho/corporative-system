namespace Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Application.ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    public interface IProfissionalSistemaAutorizacaoAnalistaTecnicoApplication : IBaseApplication<ProfissionalSistema>
    {
        VisualizarAutorizacaoAnalistaTecnicoViewModel ObterParaVisualizar(int profissionalID);
        InserirAutorizacaoAnalistaTecnicoViewModel InserirAutorizacao(InserirAutorizacaoAnalistaTecnicoViewModel viewModel, UsuarioLogado usuarioLogado);
        InserirAutorizacaoAnalistaTecnicoViewModel FinalizarAutorizacao(int profissionalID, int profissionalSistemaAnalistaTecnicoID, UsuarioLogado usuarioLogado);
    }
}
