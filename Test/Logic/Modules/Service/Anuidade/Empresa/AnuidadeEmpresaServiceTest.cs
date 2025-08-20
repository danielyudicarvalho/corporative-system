namespace Test.Logic.Modules.Service.Anuidade.Empresa
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Empresa;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Factories.Financeiro;
    using global::Domain.Logic.Interfaces.Factories.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class AnuidadeEmpresaServiceTest : AnuidadeTestBase
    {
        private readonly ITituloFactory _tituloFactory;

        public AnuidadeEmpresaServiceTest()
        {
            _tituloFactory = new TituloFactory();

            ConfigurarMok();
        }

        [Test]
        public void Empresa_Dado_Um_Titulo_Financeiro_De_Anuidade_Do_Exercício_De_Uma_Empresa_Que_Ja_Tenha_Anuidade_Do_Exercício_Não_Deve_Inserir_Por_Título()
        {
            var titulo = _tituloFactory.GerarTituloAtivo(ETipoCriterioCobranca.Anuidade_PJ);
            var anuidade = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(DateTime.Now.Year)
                .ComTitulo(titulo)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .AdicionarAnuidade(anuidade)
                .Criar();
            titulo.Pessoa = empresaSistema;
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresaSistema);

            AnuidadeEmpresaService.InserirPorTitulo(titulo, ETipoAnuidade.Integral, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dado_Um_Titulo_Financeiro_De_Anuidade_Do_Exercício_De_Uma_Empresa_Que_Foi_Cancelado_Por_Cobrança_Na_Dívida_Ativa_Não_Deve_Inserir_Por_Título()
        {
            var titulo = _tituloFactory.GerarTituloAtivo(ETipoCriterioCobranca.Anuidade_PJ);
            var anuidadeCanceladaCobranca = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA)
                .ComAno(DateTime.Now.Year)
                .ComTitulo(titulo)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .AdicionarAnuidade(anuidadeCanceladaCobranca)
                .Criar();
            titulo.Pessoa = empresaSistema;
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresaSistema);

            AnuidadeEmpresaService.InserirPorTitulo(titulo, ETipoAnuidade.Integral, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dado_Um_Titulo_Financeiro_De_Anuidade_Do_Exercício_De_Uma_Empresa_Que_Esteja_Em_Recuperação_De_Crédito_Não_Deve_Inserir_Por_Título()
        {
            var titulo = _tituloFactory.GerarTituloAtivo(ETipoCriterioCobranca.Anuidade_PJ);
            var anuidadeRecuperacaoCredito = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)
                .ComAno(DateTime.Now.Year)
                .ComTitulo(titulo)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .AdicionarAnuidade(anuidadeRecuperacaoCredito)
                .Criar();
            titulo.Pessoa = empresaSistema;
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresaSistema);

            AnuidadeEmpresaService.InserirPorTitulo(titulo, ETipoAnuidade.Integral, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dado_Um_Titulo_Financeiro_De_Anuidade_Que_Seja_De_Recuperação_De_Crédito_Não_Deve_Inserir_Por_Título()
        {
            var titulo = _tituloFactory.GerarTituloAtivo(ETipoCriterioCobranca.Anuidade_PJ);
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .Criar();
            titulo.Pessoa = empresaSistema;
            titulo.RecuperacoesCreditos.Add(new global::Domain.Logic.Entities.RecuperacaoCredito.RecuperacaoCredito());
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresaSistema);

            AnuidadeEmpresaService.InserirPorTitulo(titulo, ETipoAnuidade.Integral, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dado_Um_Titulo_Financeiro_De_Anuidade_Inserir_Por_Titulo()
        {
            var titulo = _tituloFactory.GerarTituloAtivo(ETipoCriterioCobranca.Anuidade_PJ);
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .Criar();
            titulo.Pessoa = empresaSistema;
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresaSistema);

            AnuidadeEmpresaService.InserirPorTitulo(titulo, ETipoAnuidade.Integral, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Anuidade_Empresa_Cancelamento_Anuidade_Com_Pagamento_Não_Cancelar()
        {
            var anuidade = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(ExercicioCorrente)
                .ComDataDePagamento(DateTime.Today)
                .ComAnuidadeEmpresaID(25)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(1)
                .Quite(ValorAnuidadeFaixa1)
                .Criar();
            RepositorioAnuidadeEmpresa.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(anuidade);

            var retorno = AnuidadeEmpresaService.Cancelar(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Anuidade_Empresa_Cancelamento_Anuidade_Com_Titulo_De_Renegociacao_Não_Cancelar()
        {
            var anuidade = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .DeRenegociacaoComDuasAnuidadesRenegociadas(ExercicioCorrente, ValorAnuidadeFaixa1)
                .Criar();
            RepositorioAnuidadeEmpresa.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(anuidade);

            var retorno = AnuidadeEmpresaService.Cancelar(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Anuidade_Empresa_Cancelamento_Anuidade_Com_Titulo_Com_Pagamento_Não_Cancelar()
        {
            var anuidade = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .EmAberto(ValorAnuidadeFaixa1, ExercicioCorrente)
                .Criar();
            anuidade.Titulo = TituloBuilder
                .CriarUmTitulo()
                .ComPagamento(ValorAnuidadeFaixa1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(ValorAnuidadeFaixa1)
                .Criar();
            RepositorioAnuidadeEmpresa.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(anuidade);

            var retorno = AnuidadeEmpresaService.Cancelar(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Anuidade_Empresa_Cancelamento_Anuidade_Ativa_Sem_Pagamento_Cancelar()
        {
            var anuidade = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .EmAberto(ValorAnuidadeFaixa1, ExercicioCorrente)
                .Criar();
            RepositorioAnuidadeEmpresa.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(anuidade);

            var retorno = AnuidadeEmpresaService.Cancelar(25, UsuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        private void ConfigurarMok()
        {
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaRenegociacaoEmpresa(ExercicioCorrente, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));
            RepositorioCriterio.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioCorrente, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa1));
        }
    }
}