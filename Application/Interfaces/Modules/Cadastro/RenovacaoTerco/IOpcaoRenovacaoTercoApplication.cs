namespace Application.Interfaces.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;
    using ViewModel.Cadastro.RenovacaoTerco.OpcaoProfissionalRenovacaoTerco;

    public interface IOpcaoRenovacaoTercoApplication : IBaseApplication<OpcaoProfissionalRenovacaoTerco>
    {
        OpcaoProfissionalRenovacaoTercoViewModel SalvarOpcao(OpcaoProfissionalRenovacaoTercoViewModel viewModel, UsuarioLogado usuarioLogado);
        List<OpcaoProfissionalRenovacaoTerco> ObterOpcoesAtivasPorProfissionalPorExercicioQuitacaoAnuidade(int profissionalSistemaID, int exercicioQuitacaoAnuidade);
        OpcaoProfissionalRenovacaoTercoViewModel ObterParaAlterarOpcao(int opcaoProfissionalRenovacaoTercoID, UsuarioLogado usuarioLogado);
    }
}