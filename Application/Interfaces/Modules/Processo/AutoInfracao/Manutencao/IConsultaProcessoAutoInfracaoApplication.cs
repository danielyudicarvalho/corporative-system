namespace Application.Interfaces.Modules.Processo.AutoInfracao.Manutencao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Processo.AutoInfracao.Manutencao;

    public interface IConsultaProcessoAutoInfracaoApplication : IBasePaginacaoApplication<ConsultaProcessoAutoInfracaoViewModel>
    {
        ConsultaProcessoAutoInfracaoViewModel ConsultarProcessosAguardandoRelatoPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaProcessoAutoInfracaoViewModel ConsultarProcessosRelatadoPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaProcessoAutoInfracaoViewModel ConsultarProcessosAguardandoInstrucaoTecnicaPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}