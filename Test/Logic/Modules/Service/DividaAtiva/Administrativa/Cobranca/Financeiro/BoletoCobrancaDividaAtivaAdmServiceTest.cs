namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Financeiro
{
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Administrativa.Cobranca;
    using global::Domain.Logic.Services.Financeiro.DividaAtiva.Administrativa.Cobranca;
    using Moq;
    using System.Collections.Generic;

    public abstract class BoletoCobrancaDividaAtivaAdmServiceTest
    {
        protected readonly IBoletoCobrancaDividaAtivaAdmService _service;
        protected readonly Mock<IDividaAtivaRepository> _repository;
        protected readonly Mock<IDividaAtivaMemoriaCalculoService> _dividaAtivaMemoriaCalculoService;
        protected readonly Mock<IBoletoService> _boletoService;
        protected readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        
        protected readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36, PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO, PessoaID = 36 } } };

        protected BoletoCobrancaDividaAtivaAdmServiceTest()
        {
            _repository = new Mock<IDividaAtivaRepository>();
            _dividaAtivaMemoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            _boletoService = new Mock<IBoletoService>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>(); _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);

            _service = new BoletoCobrancaDividaAtivaAdmService(_repository.Object, _dividaAtivaMemoriaCalculoService.Object, _criterioCobrancaRepository.Object, _boletoService.Object);
        }
    }
}