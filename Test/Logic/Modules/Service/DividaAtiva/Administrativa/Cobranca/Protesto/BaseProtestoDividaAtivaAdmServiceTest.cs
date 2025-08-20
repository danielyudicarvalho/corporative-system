namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Protesto
{
    using Test.Logic.Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;

    [TestFixture]
    public abstract class BaseProtestoDividaAtivaAdmServiceTest
    {
        
        protected readonly IProtestoDividaAtivaAdmService service;
        protected readonly Mock<IDividaAtivaRepository> repository;
        protected readonly Mock<IDividaAtivaMemoriaCalculoService> dividaAtivaMemoriaCalculoService;
        protected readonly Mock<IArquivarDesarquivarProcessoAdministrativoService> arquivarDesarquivarProcessoAdmService;
        protected readonly UsuarioLogado usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36, PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA, PessoaID = 36 } } };

        protected BaseProtestoDividaAtivaAdmServiceTest()
        {
            repository = new Mock<IDividaAtivaRepository>();
            dividaAtivaMemoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            arquivarDesarquivarProcessoAdmService = new Mock<IArquivarDesarquivarProcessoAdministrativoService>();
            arquivarDesarquivarProcessoAdmService
                .Setup(x => x.Arquivar(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar());
            repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);

            service = new ProtestoDividaAtivaAdmService(repository.Object, dividaAtivaMemoriaCalculoService.Object,arquivarDesarquivarProcessoAdmService.Object);
        }
    }
}