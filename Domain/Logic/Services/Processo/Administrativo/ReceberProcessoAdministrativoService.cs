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

    public class ReceberProcessoAdministrativoService : BaseProcessoAdministrativoService, IReceberProcessoAdministrativoService
    {
        public ReceberProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
        }

        public ProcessoAdministrativo Receber(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.Receber(usuarioLogado);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.EhValido = Repository.Atualizar(processoAdministrativo);
            if (processoAdministrativo.EhValido)
            {
                EnviarEmailComNotificacao(processoAdministrativo, usuarioLogado);
                processoAdministrativo.AdicionarMensagem($"O processo {processoAdministrativo.NumeroProtocoloFormatado} foi recebido com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
                processoAdministrativo.AdicionarMensagem("Não foi possível receber o processo {processoAdministrativo.NumeroProtocoloFormatado}!", ETipoMensagem.ERRO);

            return processoAdministrativo;
        }
    }
}