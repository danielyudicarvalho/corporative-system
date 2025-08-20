using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
using Domain.Logic.Interfaces.Service.Modules.Anuidade;
using Domain.Logic.Services.Anuidade.Profissional;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Financeiro;

namespace Test.Logic.Modules.Service.Anuidade.Profissional.ConversaoProrrogacao
{
    [TestFixture]
    public abstract class BaseGerarAnuidadeConversaoOuProrrogacaoTest : AnuidadeTestBase
    {
        protected BaseGerarAnuidadeConversaoOuProrrogacaoTest()
        {
            var profissionalRepository = new Mock<IProfissionalSistemaRepository>();
            var renegociacaoService = new Mock<IRenegociacaoAnuidadeService>();

            GerarAnuidadeProfissionalService = new GeraAnuidadeProfissionalService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object, AnuidadeProfissionalService,renegociacaoService.Object,profissionalRepository.Object, configuracaoModuloRepository.Object);

            ConfigurarMok();
        }

        private void ConfigurarMok()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
        }

        protected void ConfigurarCriterioCobrancaMock(decimal valorAnuidade, int exercicio)
        {
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(exercicio)
                .AnuidadeProfissionalSistema(exercicio, valorAnuidade,valorMinimoParcela)
                .Criar();

            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
        }
    }
}