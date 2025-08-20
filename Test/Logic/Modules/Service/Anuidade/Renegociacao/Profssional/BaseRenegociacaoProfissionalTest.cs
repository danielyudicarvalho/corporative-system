namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Profssional
{
    using Builders.Financeiro;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade.Poco;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade.Renegociacao;
    using Moq;
    using System;

    public abstract class BaseRenegociacaoProfissionalTest : AnuidadeTestBase
    {
        protected readonly IRenegociacaoAnuidadeServiceTest RenegociacaoAnuidadeService;
        protected CriterioCobranca CriterioCobranca;
        protected readonly Mock<IRecuperacaoCreditoCalendarioRepository> recuperacaoCreditoCalendarioRepository;

        protected BaseRenegociacaoProfissionalTest()
        {

            DataUltimoDiaJaneiro = new DateTime(ExercicioCorrente, (int)EMes.JANEIRO, 31);
            DataUltimoDiaFevereiro = new DateTime(ExercicioCorrente, (int)EMes.FEVEREIRO, 1).LastDayOfMonth();
            DataUltimoDiaMarco = new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 31);
            DataPrimeiroDiaAbril = new DateTime(ExercicioCorrente, (int)EMes.ABRIL, 1);
            DataUltimoDiaDezembro = new DateTime(ExercicioCorrente, (int)EMes.DEZEMBRO, 31);
            ExercicioGeracaoAnuidade = ExercicioCorrente;

            recuperacaoCreditoCalendarioRepository = new Mock<IRecuperacaoCreditoCalendarioRepository>();
            profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();

            RenegociacaoAnuidadeService = new RenegociacaoAnuidadeService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, AnuidadeProfissionalService, AnuidadeEmpresaService,
                 recuperacaoCreditoCalendarioRepository.Object, configuracaoModuloRepository.Object, profissionalSistemaRepository.Object, RepositorioEmpresaSistema.Object, RepositorioFeriado.Object);

            ConfigurarMok();
        }

        protected void ConfigurarCriterioCobrancaMock(decimal valorAnuidade)
        {
            CriterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .AnuidadeProfissionalSistema(ExercicioCorrente, valorAnuidade, valorMinimoParcela)
                .ComQuantidadeMaximaParcelamento(6)
                .ComAnoReferencia(ExercicioCorrente)
                .Criar();

            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca);
        }

        protected RenegociarAnuidadePoco RenegociarAnuidadePoco(ProfissionalSistema profissionalSistema)
        {
            return new RenegociarAnuidadePoco { Exercicio = ExercicioCorrente, PessoaID = 1, QuantidadeDeParcelas = 1, ProfissionalSistema = profissionalSistema };
        }

        private void ConfigurarMok()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);
            RepositorioFeriado.Setup(x => x.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            RepositorioFeriado.Setup(x => x.EhFeriado(It.IsAny<DateTime>())).Returns(false);
        }
    }
}