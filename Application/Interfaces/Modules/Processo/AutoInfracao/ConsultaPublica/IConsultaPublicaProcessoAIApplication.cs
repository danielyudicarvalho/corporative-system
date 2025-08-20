namespace Application.Interfaces.Modules.Processo.AutoInfracao.ConsultaPublica
{
    using Application.ViewModel.Processo.AutoInfracao;
    using Architecture;

    public interface IConsultaPublicaProcessoAIApplication : IBaseApplication<ConsultaPublicaProcessoAIViewModel>
    {
        ConsultaPublicaProcessoAIViewModel ConsultaDetalhadaProcessoAI(ConsultaPublicaProcessoAIViewModel viewModel);
        ConsultaPublicaProcessoAIViewModel ConsultaProcessoAI(ConsultaPublicaProcessoAIViewModel viewModel);
    }
}