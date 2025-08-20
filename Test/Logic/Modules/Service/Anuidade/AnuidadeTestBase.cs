namespace Test.Logic.Modules.Service.Anuidade
{
    using Builders.Financeiro;
    using Commons.Util;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Factories.Cadastro.Empresa;
    using global::Domain.Logic.Factories.Financeiro;
    using global::Domain.Logic.Interfaces.Factories.Cadastro.Empresa;
    using global::Domain.Logic.Interfaces.Factories.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Anuidade.Empresa;
    using global::Domain.Logic.Services.Anuidade.Profissional;
    using global::Domain.Logic.Services.Financeiro.Boleto;
    using Moq;
    using System;
    using static System.DateTime;

    public abstract class AnuidadeTestBase
    {
        protected UsuarioLogado UsuarioLogado { get; }
        protected IGeraAnuidadeEmpresaServiceTest GerarAnuidadeEmpresaService;
        protected IGeraAnuidadeProfissionalServiceTest GerarAnuidadeProfissionalService;
        protected IEmpresaSistemaFactory EmpresaSistemaFactory;
        protected ICriterioCobrancaFactory CriterioCobrancaFactory;
        protected IAnuidadeEmpresaService AnuidadeEmpresaService;
        protected ICaixaFactory CaixaFactory;
        protected IAnuidadeProfissionalService AnuidadeProfissionalService;
        protected IBoletoService BoletoService;
        protected Mock<ITituloFinanceiroRepository> RepositorioTituloFinanceiro;
        protected Mock<IAnuidadeProfissionalRepository> RepositorioAnuidadeProfissional;
        protected Mock<IAnuidadeEmpresaRepository> RepositorioAnuidadeEmpresa;
        protected Mock<IAnuidadeProfissionalParcelaRepository> RepositorioAnuidadeProfissionalParcela;
        protected Mock<IAnuidadeEmpresaParcelaRepository> RepositorioAnuidadeEmpresaParcela;
        protected Mock<ICriterioCobrancaRepository> RepositorioCriterio;
        protected Mock<IBoletoRepository> RepositorioBoleto;
        protected Mock<ICaixaRepository> RepositorioCaixa;
        protected Mock<IEmpresaSistemaRepository> RepositorioEmpresaSistema;
        protected Mock<IFeriadoRepository> RepositorioFeriado;
        protected Mock<IINPCService> InpcService;
        protected Mock<IProfissionalSistemaRepository> profissionalSistemaRepository;
        protected Mock<IRenegociacaoAnuidadeService> renegociacaoAnuidadeService;
        protected Mock<IConfiguracaoModuloRepository> configuracaoModuloRepository;        
        protected readonly decimal valorMinimoParcela = 10;
        protected readonly int ExercicioCorrente = Today.Year;
        protected int ExercicioGeracaoAnuidade = Today.Year + 1;

        protected DateTime DataUltimoDiaJaneiro;
        protected DateTime DataUltimoDiaFevereiro;
        protected DateTime DataUltimoDiaMarco;
        protected DateTime DataPrimeiroDiaAbril;
        protected DateTime DataUltimoDiaDezembro;

        protected static decimal ValorAnuidadeSuperior => new decimal(539.13);
        protected static decimal ValorAnuidadeTecnico => new decimal(269.56);

        protected static decimal ValorAnuidadeFaixa1 => new decimal(509.91);
        protected static decimal ValorAnuidadeFaixa2 => new decimal(1019.83);
        protected static decimal ValorAnuidadeFaixa3 => new decimal(1529.75);
        protected static decimal ValorAnuidadeFaixa4 => new decimal(2039.65);
        protected static decimal ValorAnuidadeFaixa5 => new decimal(2549.58);
        protected static decimal ValorAnuidadeFaixa6 => new decimal(3059.48);
        protected static decimal ValorAnuidadeFaixa7 => new decimal(4079.29);

        protected static decimal CapitalSocialFaixa1 => new decimal(50000.00);
        protected static decimal CapitalSocialFaixa2 => new decimal(200000.00);
        protected static decimal CapitalSocialFaixa3 => new decimal(500000.00);
        protected static decimal CapitalSocialFaixa4 => new decimal(1000000.00);
        protected static decimal CapitalSocialFaixa5 => new decimal(2000000.00);
        protected static decimal CapitalSocialFaixa6 => new decimal(10000000.00);
        protected static decimal CapitalSocialFaixa7 => new decimal(100000000.00);

        protected static decimal PorcentagemDesconto90PorCento => 90;
        protected static decimal PorcentagemDesconto50PorCento => 50;
        protected static decimal PorcentagemDescontoJaneiro => 15;
        protected static decimal PorcentagemDescontoFevereiro => 10;
        protected static decimal PorcentagemMulta => 20;

        protected AnuidadeTestBase()
        {
            DataUltimoDiaJaneiro = new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JANEIRO, 31);
            DataUltimoDiaFevereiro = new DateTime(ExercicioGeracaoAnuidade, (int)EMes.FEVEREIRO, 1).LastDayOfMonth();
            DataUltimoDiaMarco = new DateTime(ExercicioGeracaoAnuidade, (int)EMes.MARÇO, 31);
            DataPrimeiroDiaAbril = new DateTime(ExercicioGeracaoAnuidade, (int)EMes.ABRIL, 1);
            DataUltimoDiaDezembro = new DateTime(ExercicioCorrente, (int)EMes.DEZEMBRO, 31);
            CriterioCobrancaFactory = new CriterioCobrancaFactory();
            EmpresaSistemaFactory = new EmpresaSistemaFactory();
            CaixaFactory = new CaixaFactory();
            UsuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", GrupoAcessoID = 1, UsuarioID = 33, PessoaID = 36 };

            RepositorioTituloFinanceiro = new Mock<ITituloFinanceiroRepository>();
            RepositorioAnuidadeProfissional = new Mock<IAnuidadeProfissionalRepository>();
            RepositorioAnuidadeEmpresaParcela = new Mock<IAnuidadeEmpresaParcelaRepository>();
            RepositorioAnuidadeProfissionalParcela = new Mock<IAnuidadeProfissionalParcelaRepository>();
            RepositorioAnuidadeEmpresa = new Mock<IAnuidadeEmpresaRepository>();
            RepositorioBoleto = new Mock<IBoletoRepository>();
            RepositorioCaixa = new Mock<ICaixaRepository>();
            RepositorioCriterio = new Mock<ICriterioCobrancaRepository>();
            RepositorioEmpresaSistema = new Mock<IEmpresaSistemaRepository>();
            RepositorioFeriado = new Mock<IFeriadoRepository>();
            profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            InpcService = new Mock<IINPCService>();
            configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();            

            ConfigurarMokBase();

            AnuidadeProfissionalService = new AnuidadeProfissionalService(RepositorioAnuidadeProfissional.Object, RepositorioTituloFinanceiro.Object, RepositorioFeriado.Object, RepositorioCriterio.Object, RepositorioAnuidadeProfissionalParcela.Object, configuracaoModuloRepository.Object,profissionalSistemaRepository.Object);
            AnuidadeEmpresaService = new AnuidadeEmpresaService(RepositorioAnuidadeEmpresa.Object, RepositorioCriterio.Object, RepositorioEmpresaSistema.Object, RepositorioAnuidadeEmpresaParcela.Object, RepositorioTituloFinanceiro.Object);
            BoletoService = new BoletoService(RepositorioBoleto.Object, RepositorioCaixa.Object, RepositorioFeriado.Object, InpcService.Object, RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object);
        }

        protected decimal CalcularERetornarValorComPorcentagemDesconto(decimal valor, decimal porcentagem)
        {
            valor -= CalcularValorDeDescontoOuMulta(valor, porcentagem);

            return decimal.Round(valor, 2);
        }

        protected decimal CalcularERetornarValorComPorcentagemDeMulta(decimal valor, decimal porcentagem)
        {
            valor += CalcularValorDeDescontoOuMulta(valor, porcentagem);

            return decimal.Round(valor, 2);
        }

        protected decimal CalcularERetornarValorDuodecimo(decimal valor, int qtdDuodecimo)
        {
            valor = valor / 12 * qtdDuodecimo;

            return decimal.Round(valor, 2);
        }

        protected int ObterDuodeciomoPorMes(int mes)
        {
            return 13 - mes;
        }

        protected decimal CalcularERetornarValorDuodecimo(decimal valor, EMes mes)
        {
            //13: doze meses mais 1 para complementar a subtração, exemplo em janeiro: 13 - 1 = 12 meses de duodécimo
            var qtdDuodecimo = ObterDuodeciomoPorMes(mes.ToInt16());

            return CalcularERetornarValorDuodecimo(valor, qtdDuodecimo);
        }

        protected decimal CalcularValorDeDescontoOuMulta(decimal valor, decimal porcentagemDeDesconto)
        {
            return valor * porcentagemDeDesconto / 100;
        }

        private void ConfigurarMokBase()
        {
            var convenio = ContaBancariaConvenioBuilder
                .CriarUmNovoConvenio()
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .ComContacaGrupoParticionamento(GrupoParticionamentoBuilder
                    .CriarUmNovoGrupoParticionamento()
                    .ComNome("teste")
                    .ComGrupoParticionamentoID(1)
                    .Criar())
                .Criar();

            var contaBancaria = ContaBancariaBuilder
                .CriarUmaNovaContaBancaria()
                .ComContacaBancariaID(1)
                .ComBanco(BancoBuilder.CriarUmNovoBanco()
                    .ComBancoID(EBanco.CAIXA_ECONOMICA_FEDERAL.ToInt32())
                    .ComNome(EBanco.CAIXA_ECONOMICA_FEDERAL.Descricao())
                    .Criar()
                )
                .ComCarteiraCobranca(ECarteiraCobranca.RG)
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .AdicionarConvenio(convenio)
                .Criar();

            convenio.ContaBancaria = contaBancaria;

            var caixa = CaixaBuilder
                .CriarUmNovoCaixa()
                .ComContaBancaria(contaBancaria)
                .Criar();

            RepositorioTituloFinanceiro.Setup(_ => _.Inserir(It.IsAny<Titulo>())).Returns(true);
            RepositorioTituloFinanceiro.Setup(_ => _.Atualizar(It.IsAny<Titulo>())).Returns(true);
            RepositorioAnuidadeProfissional.Setup(_ => _.Inserir(It.IsAny<AnuidadeProfissional>())).Returns(true);
            RepositorioAnuidadeProfissional.Setup(_ => _.Atualizar(It.IsAny<AnuidadeProfissional>())).Returns(true);
            RepositorioAnuidadeProfissionalParcela.Setup(_ => _.Atualizar(It.IsAny<AnuidadeProfissionalParcela>())).Returns(true);
            RepositorioAnuidadeEmpresa.Setup(_ => _.Inserir(It.IsAny<AnuidadeEmpresa>())).Returns(true);
            RepositorioAnuidadeEmpresa.Setup(_ => _.Atualizar(It.IsAny<AnuidadeEmpresa>())).Returns(true);
            RepositorioAnuidadeEmpresaParcela.Setup(_ => _.Atualizar(It.IsAny<AnuidadeEmpresaParcela>())).Returns(true);
            RepositorioBoleto.Setup(_ => _.RetornaSequenciaNossoNumero()).Returns(999999);
            RepositorioCaixa.Setup(_ => _.ObterCaixaAtivoBoleto()).Returns(caixa);
            RepositorioFeriado.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Now);
        }
    }
}