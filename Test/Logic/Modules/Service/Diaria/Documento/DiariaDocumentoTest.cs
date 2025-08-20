namespace Test.Logic.Modules.Service.Diaria.Documento
{
    using System;
    using System.Collections.Generic;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global:: Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global:: Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global:: Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global:: Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global:: Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global:: Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global:: Domain.Logic.Services.Diaria.Documento;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class DiariaDocumentoTest
    {
        private readonly Mock<IDiariaSolicitacaoRepository> repository;
        private readonly Mock<IMensagemPadraoService> mensagemPadraoService;
        private readonly Mock<IUsuarioRepository> usuarioRepository;
        private readonly Mock<IDocumentoProcessoAdministrativoService> documentoProcessoAdministrativoService;
        private readonly Mock<IDocumentoService> documentoService;

        private readonly IDiariaDocumentoService service;

        private List<int> usuariosIDs = new List<int> {2,3};
        private string nomeBanco => "bdTeste";
        private UsuarioLogado usuarioLogado = new UsuarioLogado {UsuarioID = 2, Nome = "Usuário"};
        private List<Anexo> anexos = new List<Anexo> { new Anexo { Arquivo =  new byte[6]}};

        public DiariaDocumentoTest()
        {
            repository = new Mock<IDiariaSolicitacaoRepository>();
            mensagemPadraoService = new Mock<IMensagemPadraoService>();
            usuarioRepository = new Mock<IUsuarioRepository>();
            documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();
            documentoService = new Mock<IDocumentoService>();

            service = new DiariaDocumentoService(repository.Object,mensagemPadraoService.Object,usuarioRepository.Object,documentoService.Object,documentoProcessoAdministrativoService.Object);

            repository.Setup(x => x.Atualizar(It.IsAny<DiariaSolicitacao>())).Returns(true);

        }

        private ProcessoAdministrativo ObterProcessoAdmRetorno()
        {
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(5)
                .ComServicoID(5)
                .ComProtocolo(ProtocoloBuilder
                    .CriarUmNovoProtocolo()
                    .ComNumeroProtocolo($"{DateTime.Today.ToShortTimeString()}")
                    .Criar())
                .AdicionarDocumento(ProcessoAdmDocumentoBuilder
                    .CriarUmNovoProcessoAdmDocumento()
                    .ComDocumentoID(5)
                    .ComProcessoAdmDocumentoID(5)
                    .ComProcessoAdministrativoID(5)
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .Criar())
                .Criar();
        }
    }
}
