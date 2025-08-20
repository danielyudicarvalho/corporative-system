namespace Test.Logic.Modules.Service.Anuidade
{
    using Builders.Anuidade.Cobranca;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Empresa;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Financeiro.Boleto;
    using static System.DateTime;

    [TestFixture]
    public class Gerar2ViaBoletoAnuidadeProporcionalTest : AnuidadeTestBase
    {
        private readonly IParcelarAnuidadeServiceTest _service;
        private const decimal ValorInpc = 3.6m;

        public Gerar2ViaBoletoAnuidadeProporcionalTest()
        {
            InpcService.Setup(x => x.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(ValorInpc);

            _service = new ParcelarAnuidadeService(RepositorioTituloFinanceiro.Object, BoletoService, AnuidadeProfissionalService, AnuidadeEmpresaService, InpcService.Object, RepositorioFeriado.Object);
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Em_Que_O_Título_Financeiro_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_Em_Que_O_Título_Financeiro_Não_Seja_De_Anuidade_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
            titulo.AnuidadesProfissional.Clear();
            titulo.TipoCriterioCobrancaID = 0;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Em_Que_O_Título_Seja_De_Parcelamento_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.TotalParcelas = 2;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Anuidade_Proporcional_Em_Que_O_Título_Seja_De_Renegociação_Anuidade_Superior_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
            titulo.TipoCriterioCobrancaID = ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior.ToInt32();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Anuidade_Proporcional_Em_Que_O_Título_Seja_De_Renegociação_Anuidade_Técnico_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
            titulo.TipoCriterioCobrancaID = ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico.ToInt32();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Anuidade_Proporcional_Em_Que_O_Título_Seja_De_Renegociação_Anuidade_Empresa_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.TipoCriterioCobrancaID = ETipoCriterioCobranca.Renegociação_Anuidade_PJ.ToInt32();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Em_Que_O_Título_Não_Possua_Boleto_E_Suas_Guias_Não_Estejam_Vencidas_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.Guias.ToList().ForEach(guia => guia.DataVencimento = Today);
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Em_Que_O_Título_Possua_Boleto_Não_Vencido_E_Suas_Guias_Não_Estejam_Vencidas_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.Guias.ToList().ForEach(guia =>
            {
                guia.DataVencimento = Today;

                var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(guia.DataVencimento)
                .ComValor(guia.Valor)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(10)
                .Criar();

                guia.Boleto = boleto;
                guia.BoletoID = boleto.BoletoID;
            });
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Em_Que_O_Título_Possua_Boleto_Não_Vencido_E_Suas_Guias_Estejam_Vencidas_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.Guias.ToList().ForEach(guia =>
            {
                var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today)
                .ComValor(guia.Valor)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(10)
                .Criar();

                guia.Boleto = boleto;
                guia.BoletoID = boleto.BoletoID;
            });
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_Em_Que_O_Tipo_Da_Anuidade_Seja_Integral_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
            titulo.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Integral;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_Em_Que_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_De_Exercício_Anterior_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
            titulo.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            titulo.AnuidadesProfissional.First().Ano = Today.Year - 1;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_Em_Que_O_Tipo_Da_Anuidade_Seja_Complementar_De_Exercício_Anterior_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
            titulo.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            titulo.AnuidadesProfissional.First().Ano = Today.Year - 1;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_Em_Que_O_Tipo_Da_Anuidade_Seja_Primeira_Anuidade_De_Exercício_Anterior_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
            titulo.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            titulo.AnuidadesProfissional.First().Ano = Today.Year - 1;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_Em_Que_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Interrupção_De_Exercício_Anterior_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
            titulo.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção;
            titulo.AnuidadesProfissional.First().Ano = Today.Year - 1;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_Que_Possua_Anuidade_Do_Exercício_Em_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComDividaAtivaID(10)
                .Criar();
            var dividaAtivaAnuidade = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeProfissional(titulo.AnuidadesProfissional.Last())
                .ComDividaAtiva(dividaAtiva)
                .Criar();
            titulo.AnuidadesProfissional.Last().DividasAtiva.Add(dividaAtivaAnuidade);
            (titulo.Pessoa as ProfissionalSistema).AnuidadesProfissional = titulo.AnuidadesProfissional;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_Que_Possua_Cobrança_De_Anuidade_Do_Exercício_Para_Encaminhar_Para_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeProfissionalValido();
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
            (titulo.Pessoa as ProfissionalSistema).AnuidadeCobrancas.Add(anuidadeCobranca);
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_Em_Que_O_Título_Financeiro_Não_Seja_De_Anuidade_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.TipoCriterioCobrancaID = 0;
            titulo.AnuidadesEmpresa.Clear();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_Em_Que_O_Tipo_Da_Anuidade_Seja_Integral_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Integral;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_Em_Que_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_De_Exercício_Anterior_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            titulo.AnuidadesEmpresa.First().Ano = Today.Year - 1;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_Em_Que_O_Tipo_Da_Anuidade_Seja_Complementar_De_Exercício_Anterior_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            titulo.AnuidadesEmpresa.First().Ano = Today.Year - 1;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_Em_Que_O_Tipo_Da_Anuidade_Seja_Primeira_Anuidade_De_Exercício_Anterior_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            titulo.AnuidadesEmpresa.First().Ano = Today.Year - 1;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_Em_Que_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Interrupção_De_Exercício_Anterior_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.AnuidadesEmpresa.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção;
            titulo.AnuidadesEmpresa.First().Ano = Today.Year - 1;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_Que_Possua_Anuidade_Do_Exercício_Em_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComDividaAtivaID(10)
                .Criar();
            var dividaAtivaAnuidade = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeEmpresa(titulo.AnuidadesEmpresa.Last())
                .ComDividaAtiva(dividaAtiva)
                .Criar();
            titulo.AnuidadesEmpresa.Last().DividasAtiva.Add(dividaAtivaAnuidade);
            (titulo.Pessoa as EmpresaSistema).AnuidadesEmpresa = titulo.AnuidadesEmpresa;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_Que_Possua_Cobrança_De_Anuidade_Do_Exercício_Para_Encaminhar_Para_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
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
            (titulo.Pessoa as EmpresaSistema).AnuidadeCobrancas.Add(anuidadeCobranca);
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_2ª_Via_Anuidade_Proporcional_Que_Nao_Possua_Recalculo_De_INPC_Configurado_Para_O_Criterio_Cobranca_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();

            titulo.GuiasAtivas.First().CriterioCobranca.AcrescimosDecrescimos.Clear();

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Realizada_O_Titulo_Financeiro_Deve_Possuir_Guia_Ativa()
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TituloParcelamentoAnuidadeEmpresaValido());

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(guia => guia.GuiaSubstituidaID.HasValue));
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Realizada_O_Titulo_Financeiro_Deve_Possuir_Guia_Substituída()
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TituloParcelamentoAnuidadeEmpresaValido());

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).Any());
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Com_Boleto_Realizada_O_Titulo_Financeiro_Deve_Possuir_Guia_Substituída_Com_Boleto_Substituído()
        {
            var titulo = TituloParcelamentoAnuidadeEmpresaValido();
            titulo.Guias.ToList().ForEach(guia =>
            {
                var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(guia.DataVencimento)
                .ComValor(guia.Valor)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(10)
                .AdicionarGuia(guia)
                .Criar();

                guia.Boleto = boleto;
                guia.BoletoID = boleto.BoletoID;
            });
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(titulo);

            titulo = _service.Gerar2ViaAnuidadeProporcional(titulo.TituloID, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).Any(guia => guia.Boleto.SituacaoValorID == ESituacaoBoleto.SUBSTITUÍDO));
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Realizada_O_Titulo_Financeiro_Deve_Possuir_Guia_Ativa_De_Inpc()
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TituloParcelamentoAnuidadeEmpresaValido());

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(guia => guia.EhINPC));
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Realizada_O_Titulo_Financeiro_Deve_Possuir_Boleto_Com_Situação_Pendente()
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TituloParcelamentoAnuidadeEmpresaValido());

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(guia => guia.Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE));
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_Realizada_O_Titulo_Financeiro_Deve_Possuir_Saldo_Igual_A_Soma_Dos_Valores_Devidos_Das_Guias_Ativas()
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TituloParcelamentoAnuidadeEmpresaValido());

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(titulo.GuiasAtivas.Sum(guia => guia.ValorMenosDesconto()), titulo.Saldo);
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_Realizada_A_Parcela_Da_Anuidade_Deve_Possuir_Guias_Ativas()
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TituloParcelamentoAnuidadeEmpresaValido());

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesEmpresa.Any(anuidade => anuidade.Parcelas.Any(parcela => parcela.GuiasAtivas.Any())));
        }

        [Test]
        public void Dado_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_Realizada_A_Parcela_Da_Anuidade_Deve_Possuir_Guias_Ativas()
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TituloParcelamentoAnuidadeProfissionalValido());

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesProfissional.Any(anuidade => anuidade.Parcelas.Any(parcela => parcela.GuiasAtivas.Any())));
        }


        [Test]
        public void Ao_Gerar_2ª_Via_Anuidade_Proporcional_De_Empresa_E_A_Mesma_Possuir_Desconto_Em_Janeiro_E_A_Geracao_For_Posterior_A_Janeiro_O_Desconto_Deve_Ser_Removido()
        {
            var tituloBD = TituloParcelamentoAnuidadeEmpresaValido();

            tituloBD.Guias.First().DataVencimento = new DateTime(Today.Year, EMes.JANEIRO.ToInt16(), 1);
            tituloBD.Guias.First().ValorDesconto = decimal.Round(tituloBD.Guias.First().Valor * 0.1m, 2);

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            if (Today.Month > EMes.JANEIRO.ToInt16())
                Assert.True(titulo.GuiasAtivas.All(g => g.ValorDesconto == null));
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Anuidade_Proporcional_De_Profissional_E_A_Mesma_Possuir_Desconto_Em_Janeiro_E_A_Geracao_For_Posterior_A_Janeiro_O_Desconto_Deve_Ser_Removido()
        {
            var tituloBD = TituloParcelamentoAnuidadeProfissionalValido();

            tituloBD.Guias.First().DataVencimento = new DateTime(Today.Year, EMes.JANEIRO.ToInt16(), 1);
            tituloBD.Guias.First().ValorDesconto = decimal.Round(tituloBD.Guias.First().Valor * 0.1m, 2);

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _service.Gerar2ViaAnuidadeProporcional(10, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            if (Today.Month > EMes.JANEIRO.ToInt16())
                Assert.True(titulo.GuiasAtivas.All(g => g.ValorDesconto == null));
        }

        private Titulo TituloParcelamentoAnuidadeProfissionalValido()
        {

            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();

            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .ComDescricao(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior.Descricao())
                .Criar();
            var naturezaAcrescimoInpc = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(15)
                .ComCreditoPlanoContasContabilID(45)
                .ComDebitoPlanoContasContabilID(45)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var tipoCriterioCobrancaAcrescimoInpc = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.INPC_PF)
                .ComDescricao(ETipoCriterioCobranca.INPC_PF.Descricao())
                .Criar();
            var criterioAcrescimoInpc = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(58)
                .ComQuantidadeDiasAVencer(10)
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAcrescimoInpc)
                .ComAnoReferencia(Today.Year)
                .ComNaturezaFinanceira(naturezaAcrescimoInpc)
                .Criar();
            var acrescimoInpc = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComDataInicio(new DateTime(Today.Year, 1, 1))
                .ComDataFim(new DateTime(Today.Year, 12, 31))
                .ComCriterio(criterioAcrescimoInpc)
                .ComNaturezaFinanceira(naturezaAcrescimoInpc)
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(10)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarAcrescimoDecrescimo(acrescimoInpc)
                .Criar();
            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(11)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();

            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(10)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(10)
                .ComNumeroDeParcela(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(500)
                .ComDataVencimento(Today.AddDays(-10))
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCreditoPlanoContasContabilID(contaCredito.PlanoContasContabilID)
                .ComDebitoPlanoContasContabilID(contaDebito.PlanoContasContabilID)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .Criar();
            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComAnuidadeProfissionalParcelaID(10)
                .ComNumeroParcela(guia.NumeroParcela)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataVencimento(guia.DataVencimento)
                .ComValorPago(guia.Valor)
                .AdicionarGuia(guia)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                 .CriarUmNovoProfissional()
                 .ComPessoaID(10)
                 .ComEnderecoDeCorrespondencia()
                 .Criar();
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(Today.Year)
                .ComTipoAnuidade(ETipoAnuidade.Proporcional_de_Reabilitação)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .AdicionarParcela(parcela)
                .ComTotalDeParcelas(1)
                .ComProfissionalSistema(profissionalSistema)
                .Criar();
            parcela.AnuidadeProfissional = anuidadeProfissional;
            parcela.AnuidadeProfissionalID = anuidadeProfissional.AnuidadeProfissionalID;
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComPessoa(profissionalSistema)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.Valor)
                .ComTotalDeParcelas(1)
                .Criar();

            guia.Titulo = titulo;
            titulo.AnuidadesProfissional.Add(anuidadeProfissional);
            return titulo;
        }
        private Titulo TituloParcelamentoAnuidadeEmpresaValido()
        {
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();


            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Anuidade_PJ)
                .ComDescricao(ETipoCriterioCobranca.Anuidade_PJ.Descricao())
                .Criar();
            var naturezaAcrescimoInpc = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(15)
                .ComCreditoPlanoContasContabilID(45)
                .ComDebitoPlanoContasContabilID(45)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var tipoCriterioCobrancaAcrescimoInpc = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.INPC_PJ)
                .ComDescricao(ETipoCriterioCobranca.INPC_PJ.Descricao())
                .Criar();
            var criterioAcrescimoInpc = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(58)
                .ComQuantidadeDiasAVencer(10)
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaAcrescimoInpc)
                .ComAnoReferencia(Today.Year)
                .ComNaturezaFinanceira(naturezaAcrescimoInpc)
                .Criar();
            var acrescimoInpc = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComDataInicio(new DateTime(Today.Year, 1, 1))
                .ComDataFim(new DateTime(Today.Year, 12, 31))
                .ComCriterio(criterioAcrescimoInpc)
                .ComNaturezaFinanceira(naturezaAcrescimoInpc)
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(10)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarAcrescimoDecrescimo(acrescimoInpc)
                .Criar();
            var contaCredito = PlanoContasContabilBuilder
               .CriarUmNovoPlanoContasContabil()
               .ComSituacao(ESituacao.ATIVO)
               .ComCodigo("123456")
               .ComPlanoContasContabilID(11)
               .ComCodigoResumido("123")
               .ComNomeConta("Conta Crédito")
               .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();

            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(10)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(10)
                .ComNumeroDeParcela(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(500)
                .ComDataVencimento(Today.AddDays(-10))
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCreditoPlanoContasContabilID(contaCredito.PlanoContasContabilID)
                .ComDebitoPlanoContasContabilID(contaDebito.PlanoContasContabilID)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .Criar();
            var parcela = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComAnuidadeEmpresaParcelaID(10)
                .ComNumeroParcela(guia.NumeroParcela)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataVencimento(guia.DataVencimento)
                .ComValorPago(guia.Valor)
                .AdicionarGuia(guia)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAno(Today.Year)
                .ComTipoAnuidade(ETipoAnuidade.Proporcional_de_Reabilitação)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .AdicionarParcela(parcela)
                .ComTotalDeParcelas(1)
                .ComEmpresaSistema(empresaSistema)
                .Criar();
            parcela.AnuidadeEmpresa = anuidadeEmpresa;
            parcela.AnuidadeEmpresaID = anuidadeEmpresa.AnuidadeEmpresaID;
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComPessoa(empresaSistema)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.Valor)
                .ComTotalDeParcelas(1)
                .Criar();

            guia.Titulo = titulo;
            titulo.AnuidadesEmpresa.Add(anuidadeEmpresa);
            return titulo;
        }
    }
}