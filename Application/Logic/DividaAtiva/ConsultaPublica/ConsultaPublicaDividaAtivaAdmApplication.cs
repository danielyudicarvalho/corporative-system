namespace Application.Logic.DividaAtiva.ConsultaPublica
{
    using global::AutoMapper;
    using Application.ViewModel.DividaAtiva.ConsultaPublica;
    using Architecture;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Application.Interfaces.Modules.DividaAtiva.ConsultaPublica;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    public class ConsultaPublicaDividaAtivaAdmApplication : BaseApplication<ConsultaPublicaDividaAtivaAdmViewModel> , IConsultaPublicaDividaAtivaAdmApplication
    {
        private readonly IDividaAtivaRepository repository;
        public ConsultaPublicaDividaAtivaAdmApplication(IDividaAtivaRepository repository)
        {
            this.repository = repository;
        }
        public ConsultaPublicaDividaAtivaAdmViewModel ConsultaDetalhadaDividaAdm(ConsultaPublicaDividaAtivaAdmViewModel viewModel)
        {
            viewModel.EstadoValidoConsultaDetalhada();
            if (viewModel.EhValido)
                viewModel.DividaAtiva =
                    Mapper.Map<VisualizarDividaAtivaViewModel>(repository.ObterPorCpfCnpjInteressadoENumeroProcesso(viewModel.CpfCnpjInteressado,viewModel.NumeroProtocolo));

            return viewModel;
        }
        public ConsultaPublicaDividaAtivaAdmViewModel ConsultaDividaAdm(ConsultaPublicaDividaAtivaAdmViewModel viewModel)
        {
            viewModel.EstadoValidoConsulta();
            if (viewModel.EhValido)
                viewModel.DividaAtiva = Mapper.Map<VisualizarDividaAtivaViewModel>(repository.ObterPorNumeroProtocolo(viewModel.NumeroProtocolo));

            return viewModel;
        }
    }
}
