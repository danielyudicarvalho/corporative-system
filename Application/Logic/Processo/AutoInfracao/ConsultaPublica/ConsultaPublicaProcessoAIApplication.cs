namespace Application.Logic.Processo.AutoInfracao.ConsultaPublica
{
    using Architecture;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.AutoInfracao.ConsultaPublica;
    using ViewModel.Processo.AutoInfracao;
    using ViewModel.Processo.AutoInfracao.Visualizar;

    public class ConsultaPublicaProcessoAIApplication : BaseApplication<ConsultaPublicaProcessoAIViewModel>, IConsultaPublicaProcessoAIApplication
    {
        private readonly IProcessoAutoInfracaoRepository _repository;

        public ConsultaPublicaProcessoAIApplication(IProcessoAutoInfracaoRepository repository)
        {
            _repository = repository;
        }

        public ConsultaPublicaProcessoAIViewModel ConsultaDetalhadaProcessoAI(ConsultaPublicaProcessoAIViewModel viewModel)
        {
            viewModel.EstadoValidoConsultaDetalhada();
            if (viewModel.EhValido)
                viewModel.Processo = Mapper.Map<VisualizarProcessoAutoInfracaoViewModel>(_repository.ObterPorNumeroProtocoloCpfCnpjAutuado(viewModel.NumeroProtocolo, viewModel.CpfCnpjAutuado));

            return viewModel;
        }

        public ConsultaPublicaProcessoAIViewModel ConsultaProcessoAI(ConsultaPublicaProcessoAIViewModel viewModel)
        {
            viewModel.EstadoValidoConsulta();
            if (viewModel.EhValido)
                viewModel.Processo = Mapper.Map<VisualizarProcessoAutoInfracaoViewModel>(_repository.ObterPorNumeroProtocolo(viewModel.NumeroProtocolo));

            return viewModel;
        }
    }
}