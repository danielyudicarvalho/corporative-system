namespace Domain.Logic.Services.Processo.Administrativo
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Poco.Processo.Administrativo;
    using Entities.Processo.Administrativo;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    public class TramitarProcessoAdministrativoService : BaseProcessoAdministrativoService, ITramitarProcessoAdministrativoService
    {
        private readonly IAreaRepository areaRepository;

        public TramitarProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IAreaRepository areaRepository, IEnviarEmail enviarEmail, IUsuarioRepository usuarioRepository,
            INotificacaoService notificacaoService, IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
            this.areaRepository = areaRepository;
        }

        public ProcessoAdministrativo Tramitar(ProcessoAdmTramitar processoTramitar, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoTramitar.ProcessoAdministrativoID);
            if (!processo.EhValido) return processo;

            processoTramitar.UsuarioID = usuarioLogado.UsuarioID;
            processoTramitar.Usuario = _usuarioRepository.ObterPorID(processoTramitar.UsuarioID);
            processo.Tramitar(processoTramitar, areaRepository.AreaEstaAtiva(processoTramitar.AreaDestinoID), usuarioLogado);

            if (!processo.EhValido) return processo;

            if (!Repository.Atualizar(processo))
                processo.AdicionarQuebraDeRegra("Não foi possível tramitar o processo administrativo!");
            else
            {
                processo.AdicionarMensagem("Processo Administrativo tramitado com sucesso!", ETipoMensagem.SUCESSO);
                EnviarEmailComNotificacao(processo, usuarioLogado);
            }

            return processo;
        }
    }
}
