namespace Domain.Logic.Services.Processo.Administrativo
{
    using Commons.Util;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Processo.Administrativo;

    public class ArquivarDesarquivarProcessoAdministrativoService : BaseProcessoAdministrativoService, IArquivarDesarquivarProcessoAdministrativoService
    {
        private readonly IProcessoMotivoRepository _processoMotivoRepository;

        public ArquivarDesarquivarProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail,
            IProcessoMotivoRepository processoMotivoRepository, INotificacaoService notificacaoService, IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
            _processoMotivoRepository = processoMotivoRepository;
        }

        public ProcessoAdministrativo Arquivar(ProcessoAdministrativo processoAdministrativoTela, UsuarioLogado usuarioLogado)
        {
            return Arquivar(processoAdministrativoTela.ProcessoAdministrativoID, processoAdministrativoTela.ProcessoMotivoID ?? 0, processoAdministrativoTela.Descricao, usuarioLogado);
        }

        public ProcessoAdministrativo Arquivar(int processoAdministrativoID, int processoMotivoID, string justificativa, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.Descricao = justificativa;
            processoAdministrativo.ProcessoMotivoID = processoMotivoID;
            processoAdministrativo.ProcessoMotivo = _processoMotivoRepository.ObterPorID(processoMotivoID);

            processoAdministrativo.Arquivar(usuarioLogado);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.EhValido = Repository.Atualizar(processoAdministrativo);
            if (processoAdministrativo.EhValido)
            {
                processoAdministrativo.AdicionarMensagem($"O processo {processoAdministrativo.NumeroProtocoloFormatado} foi arquivado com sucesso!", ETipoMensagem.SUCESSO);
                EnviarEmailComNotificacao(processoAdministrativo, usuarioLogado);
            }
            else
                processoAdministrativo.AdicionarMensagem($"Não foi possível arquivar o processo {processoAdministrativo.NumeroProtocoloFormatado}!", ETipoMensagem.ERRO);

            return processoAdministrativo;

        }

        public ProcessoAdministrativo Desarquivar(ProcessoAdministrativo processoAdministrativoTela, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdministrativoTela.ProcessoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.Descricao = processoAdministrativoTela.Descricao;
            processoAdministrativo.ProcessoMotivoID = processoAdministrativoTela.ProcessoMotivoID;
            processoAdministrativo.ProcessoMotivo = _processoMotivoRepository.ObterPorID(processoAdministrativoTela.ProcessoMotivoID);

            processoAdministrativo.Desarquivar(usuarioLogado);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.EhValido = Repository.Atualizar(processoAdministrativo);
            if (processoAdministrativo.EhValido)
            {
                processoAdministrativo.AdicionarMensagem($"O processo {processoAdministrativo.NumeroProtocoloFormatado} foi desarquivado com sucesso!", ETipoMensagem.SUCESSO);
                EnviarEmailComNotificacao(processoAdministrativo, usuarioLogado);
            }
            else
                processoAdministrativo.AdicionarMensagem($"Não foi possível desarquivar o processo {processoAdministrativo.NumeroProtocoloFormatado}!", ETipoMensagem.ERRO);

            return processoAdministrativo;
        }
    }
}