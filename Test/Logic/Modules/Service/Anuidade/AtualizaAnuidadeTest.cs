namespace Test.Logic.Modules.Service.Anuidade
{
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Atendimento;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Services.Anuidade;
    using global::Domain.Logic.Services.Anuidade.Profissional;
    using global::Domain.Logic.Services.Anuidade.Renegociacao;
    using Moq;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class AtualizaAnuidadeTest : AnuidadeTestBase
    {
        private readonly IAtualizarAnuidadeService _service;

        public AtualizaAnuidadeTest()
        {
            var profissionalRepository = new Mock<IProfissionalSistemaRepository>();
            var renegociacaoService = new Mock<IRenegociacaoAnuidadeService>();

            var geraAnuidadeEmpresaService = new Mock<IGeraAnuidadeEmpresaService>();
            var geraAnuidadeProfissionalService = new Mock<IGeraAnuidadeProfissionalService>();
            var recuperacaoCreditoCalendarioRepository = new Mock<IRecuperacaoCreditoCalendarioRepository>();
            var configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();
            profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();

            var renegociacaoAnuidadeService = new RenegociacaoAnuidadeService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, AnuidadeProfissionalService, AnuidadeEmpresaService,
                 recuperacaoCreditoCalendarioRepository.Object, configuracaoModuloRepository.Object, profissionalSistemaRepository.Object, RepositorioEmpresaSistema.Object, RepositorioFeriado.Object);

            _service = new AtualizarAnuidadeService(RepositorioTituloFinanceiro.Object, geraAnuidadeEmpresaService.Object, geraAnuidadeProfissionalService.Object, AnuidadeEmpresaService, renegociacaoAnuidadeService, AnuidadeProfissionalService);
            GerarAnuidadeProfissionalService = new GeraAnuidadeProfissionalService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object, AnuidadeProfissionalService,
                renegociacaoService.Object, profissionalRepository.Object, configuracaoModuloRepository.Object);
        }

        [Test]
        public void Atualizar_Anuidade_Dado_Um_Titulo_Sem_Vínculo_Com_A_Anuidade_Profissional_Ou_Empresa_Não_Atualizar()
        {
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTotalDeParcelas(1)
                .Criar();
            ConfigurarMok(titulo);

            var retorno = _service.AtualizarAnuidade(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());

        }

        [Test]
        public void Atualizar_Anuidade_Dado_Um_Titulo_De_Parcelamento_Não_Atualizar()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(ExercicioCorrente).ComDataDePagamento(DateTime.Today)
                .ComAnuidadeProfissionalID(25)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(1)
                .Quite(ValorAnuidadeSuperior, ExercicioCorrente)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTotalDeParcelas(5)
                .Criar();
            titulo.AnuidadesProfissional.Add(anuidade);
            ConfigurarMok(titulo);

            var retorno = _service.AtualizarAnuidade(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Atualizar_Anuidade_Dado_Um_Titulo_Sem_Guais_Ativas_Não_Atualizar()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(ExercicioCorrente)
                .ComDataDePagamento(DateTime.Today)
                .ComAnuidadeProfissionalID(25)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(1)
                .Quite(ValorAnuidadeSuperior, ExercicioCorrente)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.CANCELADO)
                .ComExercicio(ExercicioCorrente)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTotalDeParcelas(1)
                .AdicionarGuia(guia)
                .Criar();
            titulo.AnuidadesProfissional.Add(anuidade);
            ConfigurarMok(titulo);

            var retorno = _service.AtualizarAnuidade(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Atualizar_Anuidade_Dado_Um_Titulo_Sem_Boleto_Não_Atualizar()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(ExercicioCorrente)
                .ComDataDePagamento(DateTime.Today)
                .ComAnuidadeProfissionalID(25)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(1)
                .Quite(ValorAnuidadeSuperior, ExercicioCorrente)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComExercicio(ExercicioCorrente)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTotalDeParcelas(1)
                .AdicionarGuia(guia)
                .Criar();
            titulo.AnuidadesProfissional.Add(anuidade);
            ConfigurarMok(titulo);

            var retorno = _service.AtualizarAnuidade(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Atualizar_Anuidade_Dado_Um_Titulo_Cujo_Boleto_Não_Esta_Vencido_Não_Atualizar()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(ExercicioCorrente)
                .ComDataDePagamento(DateTime.Today)
                .ComAnuidadeProfissionalID(25)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(1)
                .Quite(ValorAnuidadeSuperior, ExercicioCorrente)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(DateTime.Today)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoletoID(15)
                .ComBoleto(boleto)
                .ComExercicio(ExercicioCorrente)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTotalDeParcelas(1)
                .AdicionarGuia(guia)
                .Criar();
            titulo.AnuidadesProfissional.Add(anuidade);
            ConfigurarMok(titulo);

            var retorno = _service.AtualizarAnuidade(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Atualizar_Anuidade_Dado_Um_Titulo_Cujo_Critério_Cobranca_Não_E_Do_Exercício_Não_Atualizar()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(ExercicioCorrente)
                .ComDataDePagamento(DateTime.Today)
                .ComAnuidadeProfissionalID(25)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(1)
                .Quite(ValorAnuidadeSuperior, ExercicioCorrente)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(DateTime.Today.AddDays(-5))
                .Criar();
            var criterio = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(ExercicioCorrente - 1)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .Criar();
            var guia = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoletoID(15)
                .ComBoleto(boleto)
                .ComCriterioCobranca(criterio)
                .ComTitulo(new Titulo())
                .ComExercicio(ExercicioCorrente)
                .Criar();
            var titulo = TituloBuilder.CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTotalDeParcelas(1)
                .AdicionarGuia(guia)
                .Criar();
            titulo.AnuidadesProfissional.Add(anuidade);
            ConfigurarMok(titulo);

            var retorno = _service.AtualizarAnuidade(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Atualizar_Anuidade_Dado_Um_Titulo_De_Interrupcao_Ou_Cancelamento_De_Registro_Não_Atualizar()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(ExercicioCorrente)
                .ComDataDePagamento(DateTime.Today)
                .ComAnuidadeProfissionalID(25)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(1)
                .Quite(ValorAnuidadeSuperior, ExercicioCorrente)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(DateTime.Today.AddDays(-5))
                .Criar();
            var criterio = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(ExercicioCorrente - 1)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .Criar();
            var tituloSolicitacao = new Titulo();
            tituloSolicitacao.Solicitacoes.Add(new Solicitacao { ServicoID = (int)EServicoPF.Interrupção_de_Registro });
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoletoID(15)
                .ComBoleto(boleto)
                .ComCriterioCobranca(criterio)
                .ComTitulo(tituloSolicitacao)
                .ComExercicio(ExercicioCorrente)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTotalDeParcelas(1)
                .AdicionarGuia(guia)
                .Criar();
            titulo.AnuidadesProfissional.Add(anuidade);
            ConfigurarMok(titulo);

            var retorno = _service.AtualizarAnuidade(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Anuidade_Profissional_Atualizar_Anuidade_Com_Pagamento_Não_Atualizar()
        {
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(ExercicioCorrente)
                .ComDataDePagamento(DateTime.Today)
                .ComAnuidadeProfissionalID(25)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(1)
                .Quite(ValorAnuidadeSuperior, ExercicioCorrente)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(DateTime.Today.AddDays(-5))
                .Criar();
            var criterio = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(ExercicioCorrente)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoletoID(15)
                .ComBoleto(boleto)
                .ComCriterioCobranca(criterio)
                .ComTitulo(new Titulo())
                .ComExercicio(ExercicioCorrente)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTotalDeParcelas(1)
                .AdicionarGuia(guia)
                .ComPagamento(ValorAnuidadeSuperior)
                .Criar();
            titulo.AnuidadesProfissional.Add(anuidade);
            ConfigurarMok(titulo);

            var retorno = _service.AtualizarAnuidade(25, UsuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        private void ConfigurarMok(Titulo titulo)
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);
        }
    }
}