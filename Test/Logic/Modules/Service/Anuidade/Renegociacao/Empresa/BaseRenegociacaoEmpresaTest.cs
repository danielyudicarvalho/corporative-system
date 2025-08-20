namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Empresa
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade.Poco;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade.Renegociacao;
    using Moq;
    using System;

    public abstract class BaseRenegociacaoEmpresaTest : AnuidadeTestBase
    {
        protected readonly IRenegociacaoAnuidadeServiceTest _renegociacaoAnuidadeService;
        protected readonly CriterioCobranca _criterioCobranca;
        protected readonly Mock<IRecuperacaoCreditoCalendarioRepository> _recuperacaoCreditoCalendarioRepository;
        protected readonly Mock<IConfiguracaoModuloRepository> _configuracaoModuloRepository;

        protected BaseRenegociacaoEmpresaTest()
        {
            _recuperacaoCreditoCalendarioRepository = new Mock<IRecuperacaoCreditoCalendarioRepository>();
            _configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();
            profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();

            DataUltimoDiaJaneiro = new DateTime(ExercicioCorrente, (int)EMes.JANEIRO, 31);
            DataUltimoDiaFevereiro = new DateTime(ExercicioCorrente, (int)EMes.FEVEREIRO, 1).LastDayOfMonth();
            DataUltimoDiaMarco = new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 31);
            DataPrimeiroDiaAbril = new DateTime(ExercicioCorrente, (int)EMes.ABRIL, 1);
            DataUltimoDiaDezembro = new DateTime(ExercicioCorrente, (int)EMes.DEZEMBRO, 31);
            ExercicioGeracaoAnuidade = ExercicioCorrente;

            _criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .AnuidadeEmpresaSistema(ExercicioCorrente, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7)
                .ComQuantidadeMaximaParcelamento(6)
                .ComAnoReferencia(ExercicioCorrente)
                .ComValorMinimoParcela(valorMinimoParcela)
                .Criar();

            _renegociacaoAnuidadeService = new RenegociacaoAnuidadeService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, AnuidadeProfissionalService, AnuidadeEmpresaService, _recuperacaoCreditoCalendarioRepository.Object, _configuracaoModuloRepository.Object, profissionalSistemaRepository.Object, RepositorioEmpresaSistema.Object, RepositorioFeriado.Object);

            ConfigurarMok();
        }

        protected RenegociarAnuidadePoco RenegociarAnuidadePoco(EmpresaSistema empresaSistema)
        {
            return new RenegociarAnuidadePoco { Exercicio = ExercicioGeracaoAnuidade, PessoaID = 1, QuantidadeDeParcelas = 1, EmpresaSistema = empresaSistema };
        }

        private void ConfigurarMok()
        {

            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeFaixa1, ExercicioCorrente)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa1)
                .Criar());
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);
            RepositorioFeriado.Setup(x => x.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            RepositorioFeriado.Setup(x => x.EhFeriado(It.IsAny<DateTime>())).Returns(false);
        }
    }
}