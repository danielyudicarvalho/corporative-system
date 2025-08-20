using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;

namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento
{
    using Builders.Cadastro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using Moq;
    using System.Collections.Generic;

    public class BaseDocumentoProcessoAdministrativoTest
    {
        protected readonly IDocumentoProcessoAdministrativoService Service;
        protected readonly Mock<IProcessoAdministrativoRepository> ProcessoRepository;
        protected readonly Mock<IAnexoService> AnexoService;
        protected readonly Mock<IEnviarEmail> Email;
        protected readonly Mock<IUsuarioRepository> UsuarioRepository;
        protected readonly Mock<IDocumentoRepository> DocumentoRepository;
        protected readonly Mock<ICargoRepository> CargoRepository;
        protected readonly Mock<IProcessoAdmDocumentoRepository> ProcessoAdmDocumentoRepository;
        protected readonly Mock<INotificacaoService> NotificacaoService;
        protected readonly Mock<IMensagemPadraoService> MensagemPadraoService;
        protected readonly Mock<ISumarioAnexoRepository> sumarioAnexoRepository;
        protected readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        protected readonly UsuarioLogado UsuarioLogado;
        

        public BaseDocumentoProcessoAdministrativoTest()
        {
            NotificacaoService = new Mock<INotificacaoService>();
            MensagemPadraoService = new Mock<IMensagemPadraoService>();
            ProcessoRepository = new Mock<IProcessoAdministrativoRepository>();
            AnexoService = new Mock<IAnexoService>();
            Email = new Mock<IEnviarEmail>();
            UsuarioRepository = new Mock<IUsuarioRepository>();
            DocumentoRepository = new Mock<IDocumentoRepository>();
            CargoRepository = new Mock<ICargoRepository>();
            ProcessoAdmDocumentoRepository = new Mock<IProcessoAdmDocumentoRepository>();
            sumarioAnexoRepository = new Mock<ISumarioAnexoRepository>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();

            ConfigurarMockBase();

            Service = new DocumentoProcessoAdministrativoService(ProcessoRepository.Object, UsuarioRepository.Object, Email.Object, DocumentoRepository.Object, AnexoService.Object, CargoRepository.Object, ProcessoAdmDocumentoRepository.Object, NotificacaoService.Object, MensagemPadraoService.Object, sumarioAnexoRepository.Object,configuracaoSistemaService.Object);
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
            ProcessoRepository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
        }
    }
}