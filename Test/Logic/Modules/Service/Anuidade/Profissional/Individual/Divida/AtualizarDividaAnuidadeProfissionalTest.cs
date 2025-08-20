namespace Test.Logic.Modules.Service.Anuidade.Profissional.Individual
{
    using Builders.Anuidade.Cobranca;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Factories.Financeiro;
    using global::Domain.Logic.Interfaces.Factories.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade.Profissional;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AtualizarDividaAnuidadeProfissionalTest : AnuidadeTestBase
    {
        private readonly ICriterioCobrancaFactory criterioCobrancaFactory;

        public AtualizarDividaAnuidadeProfissionalTest()
        {
            profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            var renegociacaoService = new Mock<IRenegociacaoAnuidadeService>();
            criterioCobrancaFactory = new CriterioCobrancaFactory();

            ConfigurarMok();

            GerarAnuidadeProfissionalService = new GeraAnuidadeProfissionalService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object,
            AnuidadeProfissionalService, renegociacaoService.Object, profissionalSistemaRepository.Object, configuracaoModuloRepository.Object);
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_O_Profissional_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var titulo = GerarAnuidadeProfissionalService.AtualizarDividaExercicio(10, Today.Year, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_O_Profissional_Informado_Possua_Anuidade_Do_Exercício_Anterior_Em_Aberto_Deve_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("31636767400")
                .ComNome("Pessoa")
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEmail("email@gmail.com")
                .ComTelefoneCelular()
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            profissionalSistema.AnuidadesProfissional.Last(a => a.Ano == Today.Year).Parcelas.ToList().ForEach(p => p.Boleto = null);
            profissionalSistema.AnuidadesProfissional.Last(a => a.Ano == Today.Year).Titulo.Guias.Clear();
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var titulo = GerarAnuidadeProfissionalService.AtualizarDividaExercicio(profissionalSistema.PessoaID, Today.Year, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_O_Profissional_Informado_Possua_Anuidade_Do_Exercício_Em_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalValidoParaAtualizarDividaExercicio();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComDividaAtivaID(10)
                .Criar();
            var dividaAtivaAnuidade = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeProfissional(profissionalSistema.AnuidadesProfissional.Last())
                .ComDividaAtiva(dividaAtiva)
                .Criar();
            profissionalSistema.AnuidadesProfissional.Last().DividasAtiva.Add(dividaAtivaAnuidade);
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var titulo = GerarAnuidadeProfissionalService.AtualizarDividaExercicio(profissionalSistema.PessoaID, Today.Year, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_O_Profissional_Informado_Possua_Cobrança_De_Anuidade_Do_Exercício_Para_Encaminhar_Para_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalValidoParaAtualizarDividaExercicio();
            var anuidadeCobrancaExercicio = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComExercicio(Today.Year)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComAnuidadeCobrancaExercicioID(10)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .AdicionarExercicio(anuidadeCobrancaExercicio)
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .Criar();
            profissionalSistema.AnuidadeCobrancas.Add(anuidadeCobranca);
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var titulo = GerarAnuidadeProfissionalService.AtualizarDividaExercicio(profissionalSistema.PessoaID, Today.Year, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_O_Profissional_Informado_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaAtualizarDividaExercicio());

            var titulo = GerarAnuidadeProfissionalService.AtualizarDividaExercicio(10, Today.Year, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Realizada_O_Profissional_Deve_Possuir_Anuidade_Do_Exercício_Com_Guias_Ativas()
        {
            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValidoParaAtualizarDividaExercicio());

            var titulo = GerarAnuidadeProfissionalService.AtualizarDividaExercicio(10, Today.Year, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(g => g.Exercicio == Today.Year));
        }

        private ProfissionalSistema ProfissionalValidoParaAtualizarDividaExercicio()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("31636767400")
                .ComNome("Pessoa")
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEmail("email@gmail.com")
                .ComTelefoneCelular()
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarPessoaFisica(pessoaFisica)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            profissionalSistema.AnuidadesProfissional.Last(a => a.Ano == Today.Year).Parcelas.ToList().ForEach(p => p.Boleto = null);
            profissionalSistema.AnuidadesProfissional.Last(a => a.Ano == Today.Year).Titulo.Guias.Clear();

            return profissionalSistema;
        }

        private void ConfigurarMok()
        {
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente, ValorAnuidadeSuperior));
            RepositorioFeriado.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Now);
        }
    }
}