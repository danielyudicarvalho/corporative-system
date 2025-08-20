namespace Application.Logic.Processo.Administrativo.Manutencao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.Manutencao;
    using ViewModel.Processo.Administrativo.Visualizar;

    public class ConsultaProcessoAdmApplication : BaseApplication<ProcessoAdministrativo>, IConsultaProcessoAdmApplication
    {
        private readonly IConsultaProcessoAdmService _consultaProcessoAdmService;

        public ConsultaProcessoAdmApplication(IConsultaProcessoAdmService consultaProcessoAdmService)
        {
            _consultaProcessoAdmService = consultaProcessoAdmService;
        }

        public VisualizarProcessoAdministrativoViewModel ObterPorNumeroDeProtocoloParaVincularAoProcessoDeAutoDeInfracao(string numeroProtocolo, UsuarioLogado usuarioLogado)
        {
            Entidade = _consultaProcessoAdmService.ObterPorNumeroDeProtocoloParaVincularAoProcessoDeAutoDeInfracao(numeroProtocolo, usuarioLogado);

            if (Entidade.EhValido) return Mapper.Map<VisualizarProcessoAdministrativoViewModel>(Entidade);

            var viewModel = new VisualizarProcessoAdministrativoViewModel { EhValido = false };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}
