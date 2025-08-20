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

    public class RelacionarProcessoAdministrativoService : BaseProcessoAdministrativoService, IRelacionarProcessoAdministrativoService
    {
        public RelacionarProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
        }

        public ProcessoAdministrativo RelacionarProcesso(int processoAdministrativoID, string numeroProcessoRelacionado, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);

            if (!processo.EhValido) return processo;

            var processoRelacionado = Repository.ObterProcessoPorNumeroDeProtocolo(numeroProcessoRelacionado);

            processo.RelacionarProcesso(processoRelacionado, usuarioLogado);

            if (!processo.EhValido) return processo;

            if (Repository.Atualizar(processo))
                processo.AdicionarMensagem($"Processo nº {processoRelacionado.NumeroProtocoloFormatado} foi relacionado com sucesso!", ETipoMensagem.SUCESSO);
            else
                processo.AdicionarQuebraDeRegra($"Não foi possível relacionar o processo nº {processoRelacionado.NumeroProtocoloFormatado} !");

            return processo;
        }

        public ProcessoAdministrativo ExcluirRelacionamento(int processoAdministrativoID, int processoAdmRelacionadoID, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);

            if (!processo.EhValido) return processo;

            processo.ExcluirRelacionamento(processoAdmRelacionadoID, usuarioLogado);

            if (!processo.EhValido) return processo;

            if (Repository.Atualizar(processo))
                processo.AdicionarMensagem("Relacionamento excluido com sucesso!", ETipoMensagem.SUCESSO);
            else
                processo.AdicionarQuebraDeRegra($"Não foi possível excluir o relacionamento com o processo!");

            return processo;
        }
    }
}
