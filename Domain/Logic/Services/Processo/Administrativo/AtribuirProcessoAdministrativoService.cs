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

    public class AtribuirProcessoAdministrativoService : BaseProcessoAdministrativoService, IAtribuirProcessoAdministrativoService
    {
        public AtribuirProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IEnviarEmail enviarEmail, IUsuarioRepository usuarioRepository, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
        }

        public ProcessoAdministrativo Atribuir(int processoAdministrativoID, int usuarioAtribuicaoID, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);
            if (!processo.EhValido) return processo;

            processo.Atribuir(usuarioAtribuicaoID, usuarioLogado);

            if (processo.EhValido)
            {
                processo.EhValido = Repository.Atualizar(processo);
                if (!processo.EhValido)
                    processo.AdicionarQuebraDeRegra("Não foi possível atribuir o processo administrativo!");
                else
                {
                    processo.AdicionarMensagem("Processo Administrativo atribuido com sucesso!", ETipoMensagem.SUCESSO);
                    EnviarEmailComNotificacao(processo, usuarioLogado);
                }
            }

            return processo;
        }
    }
}
