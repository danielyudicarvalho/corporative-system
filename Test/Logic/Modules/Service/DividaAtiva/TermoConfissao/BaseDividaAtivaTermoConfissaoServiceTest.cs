namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao
{
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using System.Collections.Generic;

    public class BaseDividaAtivaTermoConfissaoServiceTest
    {
        protected readonly IDividaAtivaTermoConfissaoService service;
        protected readonly Mock<IDividaAtivaRepository> dividaAtivaRepository;
        protected readonly Mock<IDividaAtivaTermoConfissaoRepository> repository;
        protected readonly Mock<IBoletoRepository> boletoRepository;
        protected readonly Mock<IBoletoSistemaLegadoRepository> boletoSistemaLegadoRepository;
        protected readonly Mock<IGerarTituloDividaAtivaTermoConfissaoService> gerarTituloDividaAtivaTermoConfissaoService;
        protected readonly Mock<IDividaAtivaMemoriaCalculoService> dividaAtivaMemoriaCalculoService;
        protected readonly Mock<INovoProcessoAdministrativoService> novoProcessoAdministrativoService;
        protected readonly Mock<ICalendarioRepository> calendarioRepository;
        protected readonly UsuarioLogado usuarioLogado;
        

        public BaseDividaAtivaTermoConfissaoServiceTest()
        {
            usuarioLogado = new UsuarioLogado { GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 1, PessoaID = 1, PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA, PessoaID = 1 } } };
            dividaAtivaRepository = new Mock<IDividaAtivaRepository>();
            repository = new Mock<IDividaAtivaTermoConfissaoRepository>();
            boletoRepository = new Mock<IBoletoRepository>();
            boletoSistemaLegadoRepository = new Mock<IBoletoSistemaLegadoRepository>();
            gerarTituloDividaAtivaTermoConfissaoService = new Mock<IGerarTituloDividaAtivaTermoConfissaoService>();
            dividaAtivaMemoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            novoProcessoAdministrativoService = new Mock<INovoProcessoAdministrativoService>();
            calendarioRepository = new Mock<ICalendarioRepository>();

            repository.Setup(_ => _.Inserir(It.IsAny<DividaAtivaTermoConfissao>())).Returns(true);
            dividaAtivaRepository
                .Setup(x => x.AtualizarTodos(It.IsAny<List<DividaAtiva>>())).Returns(true);

            service = new DividaAtivaTermoConfissaoService(dividaAtivaRepository.Object, repository.Object, boletoRepository.Object, boletoSistemaLegadoRepository.Object,
                gerarTituloDividaAtivaTermoConfissaoService.Object, dividaAtivaMemoriaCalculoService.Object,novoProcessoAdministrativoService.Object,calendarioRepository.Object);
        }
    }
}