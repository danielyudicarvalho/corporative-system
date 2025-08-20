namespace Domain.Logic.Services.Processo.Administrativo
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;

    public class MonitorarProcessoAdministrativoService : BaseProcessoAdministrativoService, IMonitorarProcessoAdministrativoService
    {
        private ProcessoAdministrativo _processoAdministrativo;

        public MonitorarProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
        }

        public ProcessoAdministrativo InserirMonitor(ProcessoAdmMonitor monitor, UsuarioLogado usuarioLogado)
        {
            _processoAdministrativo = ObterPorId(monitor.ProcessoAdministrativoID);
            if (!_processoAdministrativo.EhValido) return _processoAdministrativo;

            _processoAdministrativo.AdicionarMonitorNoProcesso(_usuarioRepository.ObterPorID(monitor.UsuarioID), usuarioLogado);
            if (!_processoAdministrativo.EhValido) return _processoAdministrativo;

            _processoAdministrativo.EhValido = Repository.Atualizar(_processoAdministrativo);
            if (_processoAdministrativo.EhValido)
                _processoAdministrativo.AdicionarMensagem("Monitor inserido com sucesso!", ETipoMensagem.SUCESSO);
            else
                _processoAdministrativo.AdicionarMensagem("Não foi possível inserir o monitor!", ETipoMensagem.ERRO);

            return _processoAdministrativo;
        }

        public ProcessoAdministrativo ExcluirMonitor(ProcessoAdmMonitor monitor, UsuarioLogado usuarioLogado)
        {
            _processoAdministrativo = ObterPorId(monitor.ProcessoAdministrativoID);
            if (!_processoAdministrativo.EhValido) return _processoAdministrativo;

            _processoAdministrativo.ExcluirMonitorNoProcesso(monitor.UsuarioID, usuarioLogado);
            if (!_processoAdministrativo.EhValido) return _processoAdministrativo;

            _processoAdministrativo.EhValido = Repository.Atualizar(_processoAdministrativo);
            if (_processoAdministrativo.EhValido)
                _processoAdministrativo.AdicionarMensagem("Monitor excluído com sucesso!", ETipoMensagem.SUCESSO);
            else
                _processoAdministrativo.AdicionarMensagem("Não foi possível excluir o monitor!", ETipoMensagem.ERRO);

            return _processoAdministrativo;
        }
    }
}