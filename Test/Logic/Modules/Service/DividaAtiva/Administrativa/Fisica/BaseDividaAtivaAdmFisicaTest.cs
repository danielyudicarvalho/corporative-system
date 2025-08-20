namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica
{
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Entities.Cadastro.Postagem;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Postagem;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.ControlePostagem;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa.Fisica;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public abstract class BaseDividaAtivaAdmFisicaTest : BaseServiceTest
    {
        protected const decimal _valorINPC = 10;
        protected const string _numeroAR = "AR123456789BR";
        protected readonly Mock<IDividaAtivaRepository> _repository;
        protected readonly Mock<INovoProcessoAdministrativoService> _novoProcessoAdministrativoService;
        protected readonly Mock<IPessoaRepository> _pessoaRepository;
        protected readonly IDividaAtivaAdmFisicaService _service;
        protected readonly Mock<IINPCService> _inpcService;
        protected readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        protected readonly Mock<IFeriadoRepository> _feriadoRepository;
        protected readonly Mock<IProfissionalSistemaRepository> _profissionalSistemaRepository;
        protected readonly Mock<IEmpresaSistemaRepository> _empresaSistemaRepository;
        protected readonly Mock<ITituloFinanceiroRepository> tituloFinanceiroRepository;
        protected readonly Mock<IGerarProcessoDividaAtivaAnuidadeService> _gerarProcessoDividaAtivaAnuidadeService;
        protected readonly Mock<IGeraAnuidadeProfissionalService> _geraAnuidadeProfissionalService;
        protected readonly Mock<IGeraAnuidadeEmpresaService> _geraAnuidadeEmpresaService;
        protected readonly Mock<IProcessoAdmPostagemService> _processoAdmPostagemService;
        protected readonly Mock<IProcessoAIInstanciaJulgadoraRepository> _processoAIInstanciaJulgadoraRepository;
        protected readonly Mock<IRestricaoRepository> _restricaoRepository;

        protected BaseDividaAtivaAdmFisicaTest()
        {
            _usuarioLogado.PessoaAreas.ToList().ForEach(pessoaArea => pessoaArea.AreaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA);

            _gerarProcessoDividaAtivaAnuidadeService = new Mock<IGerarProcessoDividaAtivaAnuidadeService>();
            _repository = new Mock<IDividaAtivaRepository>();
            _novoProcessoAdministrativoService = new Mock<INovoProcessoAdministrativoService>();
            _pessoaRepository = new Mock<IPessoaRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _inpcService = new Mock<IINPCService>();
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            _empresaSistemaRepository = new Mock<IEmpresaSistemaRepository>();
            tituloFinanceiroRepository = new Mock<ITituloFinanceiroRepository>();
            _geraAnuidadeEmpresaService = new Mock<IGeraAnuidadeEmpresaService>();
            _geraAnuidadeProfissionalService = new Mock<IGeraAnuidadeProfissionalService>();
            _processoAdmPostagemService = new Mock<IProcessoAdmPostagemService>();
            _processoAIInstanciaJulgadoraRepository = new Mock<IProcessoAIInstanciaJulgadoraRepository>();
            _restricaoRepository = new Mock<IRestricaoRepository>();
            var calculoDataTermoInicialDividaAtivaAIService = new Mock<ICalculoDataTermoInicialDividaAtivaAIService>();

            _service = new DividaAtivaAdmFisicaService(_repository.Object, _novoProcessoAdministrativoService.Object, _pessoaRepository.Object, _inpcService.Object, _criterioCobrancaRepository.Object,
                _feriadoRepository.Object, _profissionalSistemaRepository.Object, _empresaSistemaRepository.Object, tituloFinanceiroRepository.Object, _geraAnuidadeProfissionalService.Object,
                _geraAnuidadeEmpresaService.Object, _gerarProcessoDividaAtivaAnuidadeService.Object, _processoAdmPostagemService.Object, _processoAIInstanciaJulgadoraRepository.Object, _restricaoRepository.Object,
                calculoDataTermoInicialDividaAtivaAIService.Object);

            _novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1000 });
            _repository.Setup(x => x.Inserir(It.IsAny<DividaAtiva>())).Returns(true);
            _repository.Setup(x => x.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorINPC);
            _geraAnuidadeProfissionalService.Setup(_ => _.GerarDividaAnuidade(It.IsAny<ProfissionalSistema>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new Titulo());
            _geraAnuidadeEmpresaService.Setup(_ => _.GerarDividaAnuidade(It.IsAny<EmpresaSistema>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new Titulo());
        }

        protected DateTime DataPrescricaoAnuidadePasso2(int exercicio)
        {
            return new DateTime(exercicio, (int)EMes.ABRIL, 1).CalcularPrazoPrescricional();
        }
        protected ProcessoAdmPostagem ProcessoAdmPostagemVinculado(DividaAtiva dividaAtiva)
        {
            return new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID)
            {
                ProcessoAdmPostagemID = new Random().Next(1000)
            };
        }
        protected ProcessoAdmPostagem ProcessoAdmPostagemInformadoAR(ProcessoAdmPostagem processoAdmPostagem, ControlePostagem controlePostagem, DateTime dataCastroAR)
        {
            processoAdmPostagem.InformarNumeroAR(controlePostagem, dataCastroAR, _usuarioLogado);
            return processoAdmPostagem;
        }
        protected ProcessoAdmPostagem ProcessoAdmPostagemDataPostagem(ProcessoAdmPostagem processoAdmPostagem, DateTime dataPostagem)
        {
            processoAdmPostagem.InformarPostagem(dataPostagem, _usuarioLogado.UsuarioID);
            return processoAdmPostagem;
        }
        protected ProcessoAdmPostagem ProcessoAdmPostagemReceberAR(ProcessoAdmPostagem processoAdmPostagem, ReceberAR receberAR)
        {
            processoAdmPostagem.ReceberAROuSuaDevolucao(receberAR, _usuarioLogado);
            return processoAdmPostagem;
        }
    }
}