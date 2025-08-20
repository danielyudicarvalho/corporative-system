namespace Application.Logic.Processo.Administrativo.ConsultaPublica
{
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.ConsultaPublica;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.ConsultaPublica;
    using ViewModel.Processo.Administrativo.ConsultaPublica;
    using ViewModel.Processo.Administrativo.Manutencao;
    using ViewModel.Processo.Administrativo.Visualizar;

    public class ConsultaPublicaProcessoAdministrativoApplication : IConsultaPublicaProcessoAdministrativoApplication
    {
        private readonly IConsultaPublicaProcessoAdministrativoService _service;

        public ConsultaPublicaProcessoAdministrativoApplication(IConsultaPublicaProcessoAdministrativoService service)
        {
            _service = service;
        }

        public ConsultaPublicaProcessoPublicoExternoViewModel ConsultaProcessoPublicoExterno(ConsultaPublicaProcessoPublicoExternoViewModel viewModel)
        {
            var processoAdministrativo = _service.ConsultaProcessoPublicoExterno(viewModel.NumeroProtocolo);

            viewModel.EhValido = processoAdministrativo.EhValido;
            viewModel.AdicionarMensagens(processoAdministrativo.ObterMensagens());

            if (viewModel.EhValido) viewModel.ProcessoAdministrativo = Mapper.Map<ResultadoConsultaProcessoAdministrativoViewModel>(processoAdministrativo);

            return viewModel;
        }

        public ConsultaPublicaProcessoPublicoInternoViewModel ConsultaProcessoPublicoInterno(ConsultaPublicaProcessoPublicoInternoViewModel viewModel)
        {
            var processoAdministrativo = _service.ConsultaProcessoPublicoInterno(viewModel.NumeroProtocolo, viewModel.CpfCnpj);

            viewModel.EhValido = processoAdministrativo.EhValido;
            viewModel.AdicionarMensagens(processoAdministrativo.ObterMensagens());

            if (viewModel.EhValido) viewModel.ProcessoAdministrativo = Mapper.Map<VisualizarProcessoAdministrativoViewModel>(processoAdministrativo);

            return viewModel;
        }

        public VisualizarProcessoAdministrativoViewModel ObterPorNumeroProtocoloTipoPublicacao(string numeroProtocolo)
        {
            var processoAdministrativo = _service.ObterPorNumeroProtocoloTipoPublicacao(numeroProtocolo);

            var viewModel = Mapper.Map<VisualizarProcessoAdministrativoViewModel>(processoAdministrativo);
            viewModel.EhValido = processoAdministrativo.EhValido;
            viewModel.AdicionarMensagens(processoAdministrativo.ObterMensagens());
            return viewModel;
        }
    }
}