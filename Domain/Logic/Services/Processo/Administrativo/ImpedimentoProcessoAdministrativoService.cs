namespace Domain.Logic.Services.Processo.Administrativo
{
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;

    public class ImpedimentoProcessoAdministrativoService : BaseProcessoAdministrativoService, IImpedimentoProcessoAdministrativoService
    {
        private readonly IProcessoMotivoRepository _processoMotivoRepository;

        public ImpedimentoProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail,
            IProcessoMotivoRepository processoMotivoRepository, INotificacaoService notificacaoService, IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
            _processoMotivoRepository = processoMotivoRepository;
        }

        public ProcessoAdministrativo InterromperRemoverImpedimento(ProcessoAdministrativo processoAdministrativoTela, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdministrativoTela.ProcessoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;
            var msgErro = processoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.INTERROMPIDO ? "Remover o Impedimento do" : "Interromper o";
            var msgSucesso = processoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.INTERROMPIDO ? "Reativado" : "Interrompido";

            processoAdministrativo.Descricao = processoAdministrativoTela.Descricao;
            processoAdministrativo.ProcessoMotivoID = processoAdministrativoTela.ProcessoMotivoID;
            processoAdministrativo.ProcessoMotivo = _processoMotivoRepository.ObterPorID(processoAdministrativoTela.ProcessoMotivoID);

            processoAdministrativo.InterromperRemoverImpedimento(usuarioLogado);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.EhValido = Repository.Atualizar(processoAdministrativo);
            if (processoAdministrativo.EhValido)
            {
                processoAdministrativo.AdicionarMensagem($"O processo {processoAdministrativo.NumeroProtocoloFormatado} foi {msgSucesso} com sucesso!", ETipoMensagem.SUCESSO);
                EnviarEmailComNotificacao(processoAdministrativo, usuarioLogado);
            }
            else
                processoAdministrativo.AdicionarMensagem($"Não foi possível {msgErro} processo {processoAdministrativo.NumeroProtocoloFormatado}!", ETipoMensagem.ERRO);

            return processoAdministrativo;
        }
    }
}