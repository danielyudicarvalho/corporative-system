namespace Domain.Logic.Services.Processo.Administrativo
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.TipoPublicacao;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;

    public class AssociarProcessoTipoPublicacaoService : BaseProcessoAdministrativoService, IAssociarProcessoTipoPublicacaoService
    {
        private new readonly ITipoPublicacaoProcessoAdmRepository _repository;

        public AssociarProcessoTipoPublicacaoService(IProcessoAdministrativoRepository processoAdministrativoRepository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail,
            ITipoPublicacaoProcessoAdmRepository repository, INotificacaoService notificacaoService, IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService)
            : base(processoAdministrativoRepository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
            _repository = repository;
        }

        public ProcessoAdministrativo AssociarTipoPublicacao(ProcessoAdmTipoPublicacao processoAdmTipoPublicacao, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdmTipoPublicacao.ProcessoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdmTipoPublicacao.TipoPublicacaoProcessoAdm = _repository.ObterPorID(processoAdmTipoPublicacao.TipoPublicacaoProcessoAdmID);
            processoAdministrativo.AssociarTipoPublicacao(processoAdmTipoPublicacao, usuarioLogado);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.EhValido = Repository.Atualizar(processoAdministrativo);
            if (processoAdministrativo.EhValido)
                processoAdministrativo.AdicionarMensagem($"Tipo publicação {processoAdmTipoPublicacao.TipoPublicacaoProcessoAdm.Descricao} associada com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAdministrativo.AdicionarMensagem($"Não foi possível associar o tipo de publicação {processoAdmTipoPublicacao.TipoPublicacaoProcessoAdm.Descricao}!", ETipoMensagem.ERRO);

            return processoAdministrativo;
        }

        public ProcessoAdministrativo AtivarTipoPublicacao(ProcessoAdmTipoPublicacao processoAdmTipoPublicacao, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdmTipoPublicacao.ProcessoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.AtivarTipoPublicacao(processoAdmTipoPublicacao, usuarioLogado);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.EhValido = Repository.Atualizar(processoAdministrativo);
            if (processoAdministrativo.EhValido)
                processoAdministrativo.AdicionarMensagem("Tipo publicação ativada com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAdministrativo.AdicionarMensagem("Não foi possível ativar o tipo de publicação!", ETipoMensagem.ERRO);

            return processoAdministrativo;
        }

        public ProcessoAdministrativo ExcluirTipoPublicacao(ProcessoAdmTipoPublicacao processoAdmTipoPublicacao, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdmTipoPublicacao.ProcessoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.ExcluirTipoPublicacao(processoAdmTipoPublicacao, usuarioLogado);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.EhValido = Repository.Atualizar(processoAdministrativo);
            if (processoAdministrativo.EhValido)
                processoAdministrativo.AdicionarMensagem("Tipo publicação excluída com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAdministrativo.AdicionarMensagem("Não foi possível excluir o tipo de publicação!", ETipoMensagem.ERRO);

            return processoAdministrativo;
        }
    }
}