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

    public class AnexoProcessoAdministrativoService : BaseProcessoAdministrativoService, IAnexoProcessoAdministrativoService
    {
        public AnexoProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService,IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
        }

        public ProcessoAdministrativo AnexarProcesso(int processoAdministrativoID, string numeroProcessoAnexado, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);

            if (!processo.EhValido) return processo;

            var processoAnexo = Repository.ObterProcessoPorNumeroDeProtocolo(numeroProcessoAnexado);

            processo.AnexarProcesso(processoAnexo, usuarioLogado);

            if (!processo.EhValido) return processo;

            if (Repository.Atualizar(processo))
                processo.AdicionarMensagem($"Processo nº {processoAnexo.NumeroProtocoloFormatado} anexado com sucesso!", ETipoMensagem.SUCESSO);
            else
                processo.AdicionarQuebraDeRegra($"Não foi possível anexar o processo nº {processoAnexo.NumeroProtocoloFormatado} !");

            return processo;
        }

        public ProcessoAdministrativo RemoverProcessoAnexo(int processoAdministrativoID, int processoAnexadoID, string numeroProcessoAnexado, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);

            if (!processo.EhValido) return processo;

            processo.RemoverProcessoAnexo(processoAnexadoID, usuarioLogado);

            if (!processo.EhValido) return processo;

            if (Repository.Atualizar(processo))
                processo.AdicionarMensagem($"Processo nº {numeroProcessoAnexado} anexo removido com sucesso!", ETipoMensagem.SUCESSO);
            else
                processo.AdicionarQuebraDeRegra($"Não foi possível remover o processo anexado nº {numeroProcessoAnexado} !");

            return processo;
        }
    }
}
