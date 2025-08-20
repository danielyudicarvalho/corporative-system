namespace Application.Interfaces.Modules.Eleicao
{
    using Application.ViewModel.Eleicao;
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    public interface IOpcaoLocalVotacaoApplication : IBaseApplication<ProfissionalSistema>
    {
        RealizarOpcaoLocalVotacaoViewModel RealizarOpcao(RealizarOpcaoLocalVotacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        RealizarOpcaoLocalVotacaoViewModel ObterProfissionalParaRealizarOpcao(UsuarioLogado usuarioLogado);
    }
}
