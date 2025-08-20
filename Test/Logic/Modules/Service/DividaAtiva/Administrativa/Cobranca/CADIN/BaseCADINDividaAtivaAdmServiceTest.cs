namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.CADIN
{
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using static System.DateTime;

    [TestFixture]
    public abstract class BaseCADINDividaAtivaAdmServiceTest
    {
        protected readonly ICADINDividaAtivaAdmService _service;
        protected readonly Mock<IDividaAtivaRepository>_repository;
        protected readonly Mock<IDividaAtivaMemoriaCalculoService> _dividaAtivaMemoriaCalculoService;
        protected readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36, PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA, PessoaID = 36 } } };

        protected BaseCADINDividaAtivaAdmServiceTest()
        {
            _repository = new Mock<IDividaAtivaRepository>();
            _dividaAtivaMemoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComCalculo("Teste")
                .ComUsuarioCadastroID(5)
                .ComValorOriginal(900)
                .ComValorAtualizado(1000)
                .ComDataCadastro(Now)
                .Criar();
            
            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculo);

            _service = new CADINDividaAtivaAdmService(_repository.Object, _dividaAtivaMemoriaCalculoService.Object);
        }
    }
}