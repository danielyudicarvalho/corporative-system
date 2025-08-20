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

    public class AndamentoProcessoAdministrativoService : BaseProcessoAdministrativoService, IAndamentoProcessoAdministrativoService
    {
        public AndamentoProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IEnviarEmail enviarEmail, IUsuarioRepository usuarioRepository, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService,IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {

        }

        public ProcessoAdministrativo Atualizar(int processoAdministrativoID, string descricao, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);
            if (!processo.EhValido) return processo;

            processo.AtualizarAndamento(descricao, usuarioLogado);
            if (!processo.EhValido) return processo;

            processo.EhValido = Repository.Atualizar(processo);
            if (!processo.EhValido)
                processo.AdicionarQuebraDeRegra("Não foi possível atualizar o andamento do processo administrativo!");
            else
            {
                processo.AdicionarMensagem("Andamento do processo administrativo atualizado com sucesso!", ETipoMensagem.SUCESSO);
                EnviarEmailComNotificacao(processo, usuarioLogado);
            }

            return processo;
        }
    }
}
