namespace Test.Logic.Modules.Service.Processo.Administrativo.TipoPublicacao
{
    using Builders.Cadastro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using Moq;
    using System.Collections.Generic;

    public class BaseProcessoAdmTipoPublicacaoTest
    {
        protected readonly IAssociarProcessoTipoPublicacaoService Service;
        protected readonly Mock<IProcessoAdministrativoRepository> Repository;
        protected readonly Mock<ITipoPublicacaoProcessoAdmRepository> TipoPublicacaoProcessoAdmRepository;
        protected readonly Mock<INotificacaoService> NotificacaoService;
        protected readonly Mock<IMensagemPadraoService> MensagemPadraoService;
        protected readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        protected readonly UsuarioLogado UsuarioLogado;

        public BaseProcessoAdmTipoPublicacaoTest()
        {
            Repository = new Mock<IProcessoAdministrativoRepository>();
            TipoPublicacaoProcessoAdmRepository = new Mock<ITipoPublicacaoProcessoAdmRepository>();
            NotificacaoService = new Mock<INotificacaoService>();
            MensagemPadraoService = new Mock<IMensagemPadraoService>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            var email = new Mock<IEnviarEmail>();
            var usuarioRepository = new Mock<IUsuarioRepository>();
            ConfigurarMockBase();

            Service = new AssociarProcessoTipoPublicacaoService(Repository.Object, usuarioRepository.Object, email.Object, TipoPublicacaoProcessoAdmRepository.Object, NotificacaoService.Object, MensagemPadraoService.Object,configuracaoSistemaService.Object);
            UsuarioLogado = new UsuarioLogado
            {
                CPF = "74243246599",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 99,
                Nome = "Teste",
                PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 1, Area = new Area { Descricao = "Área" } } }
            };
        }

        private void ConfigurarMockBase()
        {
            var mensagemPadrao = MensagemPadraoBuilder
                .CriarUmaNovaMensagemPadrao()
                .ComTitulo("Titulo")
                .ComMensagem("Mensagem")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            MensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);
            Repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
        }
    }
}