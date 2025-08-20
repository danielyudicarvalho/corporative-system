namespace Application.Interfaces.Modules.Diaria.Manutencao.Solicitacao
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Diaria.Manutencao.Solicitacao.Demonstrativo;

    public interface IConsultaDemonstrativoDiariaSolicitacaoApplication : IBasePaginacaoApplication<ConsultaDemonstrativoDiariaSolicitacaoViewModel>
    {
        EmissorDeRelatorio EmitirRelatorio(int pessoaFisicaID, int anoReferencia);
        ConsultaDemonstrativoDiariaSolicitacaoViewModel ConsultarPaginacaoPorBeneficiario(ConsultaDemonstrativoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}