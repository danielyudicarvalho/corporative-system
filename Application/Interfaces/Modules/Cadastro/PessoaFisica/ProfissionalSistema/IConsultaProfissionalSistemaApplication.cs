namespace Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Cadastro.ProfissionalSistema.Manutencao;

    public interface IConsultaProfissionalSistemaApplication : IBasePaginacaoApplication<ConsultaProfissionalSistemaViewModel>
    {
        ConsultaProfissionalSistemaViewModel ConsultarPaginacaoModal(ConsultaProfissionalSistemaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}