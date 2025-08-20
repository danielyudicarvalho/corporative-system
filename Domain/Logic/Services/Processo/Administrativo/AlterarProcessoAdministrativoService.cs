namespace Domain.Logic.Services.Processo.Administrativo
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;

    public class AlterarProcessoAdministrativoService : BaseProcessoAdministrativoService, IAlterarProcessoAdministrativoService
    {
        private new readonly IProcessoAdministrativoRepository _repository;
        private readonly IAreaRepository _areaRepository;

        public AlterarProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IAreaRepository areaRepository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
            _repository = repository;
            _areaRepository = areaRepository;
        }

        public ProcessoAdministrativo ObterParaAlterar(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.VerificaSePodeSerAlterado(usuarioLogado);
            return processoAdministrativo;
        }

        public ProcessoAdministrativo Alterar(ProcessoAdministrativo processoAdministrativoTela, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativoBD = EstadoValidoAlterar(processoAdministrativoTela, usuarioLogado);
            if (!processoAdministrativoBD.EhValido) return processoAdministrativoBD;

            processoAdministrativoTela.AreaInteressada = processoAdministrativoBD.AreaInteressadaID != processoAdministrativoTela.AreaInteressadaID ? _areaRepository.ObterPorID(processoAdministrativoTela.AreaInteressadaID) : null;
            processoAdministrativoBD.Alterar(processoAdministrativoTela, usuarioLogado.UsuarioID);
            if (!processoAdministrativoBD.EhValido) return processoAdministrativoBD;

            processoAdministrativoBD.EhValido = _repository.Atualizar(processoAdministrativoBD);
            if (processoAdministrativoBD.EhValido)
            {
                processoAdministrativoBD.AdicionarMensagem($"Processo nº {processoAdministrativoBD.NumeroProtocoloFormatado} alterado com sucesso!", ETipoMensagem.SUCESSO);
                EnviarEmailComNotificacao(processoAdministrativoBD, usuarioLogado);
            }
            else
                processoAdministrativoBD.AdicionarMensagem($"Não foi possível alterar o processo nº {processoAdministrativoBD.NumeroProtocoloFormatado}!", ETipoMensagem.ERRO);

            return processoAdministrativoBD;
        }

        private ProcessoAdministrativo EstadoValidoAlterar(ProcessoAdministrativo processoAdministrativoTela, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterParaAlterar(processoAdministrativoTela.ProcessoAdministrativoID, usuarioLogado);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativoTela.NaturezaProcessoAdministrativo = processoAdministrativo.NaturezaProcesso;
            processoAdministrativoTela.EstadoValidoAlterar(_repository.ExisteProcessoPorNumeroDeProtocolo(processoAdministrativoTela.NumeroProtocolo, processoAdministrativoTela.ProcessoAdministrativoID));
            if (!processoAdministrativoTela.EhValido) return processoAdministrativoTela;

            return processoAdministrativo;
        }
    }
}