namespace Application.Interfaces.Modules.Diaria.Manutencao.Solicitacao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Diaria.Manutencao.Solicitacao;

    public interface IConsultaDiariaSolicitacaoApplication : IBasePaginacaoApplication<ConsultaDiariaSolicitacaoViewModel>
    {
        ConsultaDiariaSolicitacaoViewModel ConsultarPaginacaoPorBeneficiario(ConsultaDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}