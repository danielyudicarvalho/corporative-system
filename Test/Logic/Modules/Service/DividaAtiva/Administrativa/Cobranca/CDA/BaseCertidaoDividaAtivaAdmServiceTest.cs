namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.CDA
{
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca.CDA;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;

    [TestFixture]
    public abstract class BaseCertidaoDividaAtivaAdmServiceTest
    {
        protected readonly ICertidaoDividaAtivaAdmService _service;
        protected readonly Mock<IDividaAtivaRepository> _repository;
        protected readonly Mock<IDividaAtivaMemoriaCalculoService> _dividaAtivaMemoriaCalculoService;
        protected readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdministrativoService;
        protected readonly Mock<IDocumentoService> _documentoService;
        protected readonly Mock<IProtocoloService> _protocoloService;
        protected readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36, PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO, PessoaID = 36 } } };

        protected BaseCertidaoDividaAtivaAdmServiceTest()
        {
            _repository = new Mock<IDividaAtivaRepository>();
            _dividaAtivaMemoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            _documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();
            _documentoService = new Mock<IDocumentoService>();
            _protocoloService = new Mock<IProtocoloService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);

            _service = new CertidaoDividaAtivaAdmService(_repository.Object, _dividaAtivaMemoriaCalculoService.Object, _documentoProcessoAdministrativoService.Object, _documentoService.Object, _protocoloService.Object);
        }
    }
}