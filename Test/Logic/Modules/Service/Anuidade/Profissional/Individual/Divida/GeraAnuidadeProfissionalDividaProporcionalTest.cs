using Domain.Logic.ConstantTypes.Cadastro;

namespace Test.Logic.Modules.Service.Anuidade.Profissional.Individual
{
    using Builders.Administracao;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Anuidade;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using static System.DateTime;

    [TestFixture]
    public partial class GeraAnuidadeProfissionalTest
    {
        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Em_Que_O_Profissional_Não_Possua_Título_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Em_Que_O_Profissional_Seja_Provisório_Vencido_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorProvisorioVencido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Em_Que_O_Profissional_Possua_Anuidade_Do_Exercício_Que_Foi_Cancelada_Por_Cobrança_Na_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var anuidadeCanceladaPorCobranca = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComAno(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA)
                .Criar();
            profissional.AnuidadesProfissional.Add(anuidadeCanceladaPorCobranca);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Em_Que_O_Profissional_Possua_Anuidade_Do_Exercício_Que_Esteja_Em_Recuperação_De_Crédito_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var anuidadeRecuperacaoCredito = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComAno(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)
                .Criar();
            profissional.AnuidadesProfissional.Add(anuidadeRecuperacaoCredito);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Em_Que_O_Profissional_Possua_Anuidade_Ativa_Para_O_Exercício_Da_Dívida_A_Ser_Gerada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Em_Que_A_Dívida_A_Ser_Gerada_Seja_Anterior_Ao_Registro_Do_Profissional_O_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComDataDeRegistroEm(Today.AddDays(-1))
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioCorrente - 1, EMes.JANEIRO, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Em_Que_A_Dívida_A_Ser_Gerada_Não_Esteja_Ativa_Nas_Anuidades_Do_Profissional_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_O_Tipo_Da_Anuidade_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Primeira_Anuidade, titulo.AnuidadesProfissional.Last().TipoAnuidadeValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_O_Vencimento_Da_Anuidade_Deve_Ser_O_Último_Dia_Do_Mês_Da_Solicitação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var dataSolicitacao = new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JANEIRO, 1).LastDayOfMonth();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(dataSolicitacao, titulo.DataVencimento);
            Assert.AreEqual(dataSolicitacao, titulo.AnuidadesProfissional.Last().Parcelas.Last().DataVencimento);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_A_Quantidade_De_Duodécimos_Deve_Estar_Preenchida()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo.HasValue);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_A_Data_Da_Solicitação_Deve_Estar_Preenchida()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesProfissional.Last().DataSolicitacao.HasValue);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Janeiro_A_Quantidade_De_Duodécimos_Deve_Ser_12_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Janeiro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(12, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JANEIRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Fevereiro_A_Quantidade_De_Duodécimos_Deve_Ser_11_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Fevereiro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(11, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.FEVEREIRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Março_A_Quantidade_De_Duodécimos_Deve_Ser_10_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Março()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(10, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.MARÇO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Abril_A_Quantidade_De_Duodécimos_Deve_Ser_9_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Abril()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(9, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.ABRIL, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Maio_A_Quantidade_De_Duodécimos_Deve_Ser_8_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Maio()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(8, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.MAIO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_A_Quantidade_De_Duodécimos_Deve_Ser_7_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Junho()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(7, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JUNHO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Julho_A_Quantidade_De_Duodécimos_Deve_Ser_6_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Julho()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(6, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JULHO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Agosto_A_Quantidade_De_Duodécimos_Deve_Ser_5_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Agosto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(5, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.AGOSTO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Setembro_A_Quantidade_De_Duodécimos_Deve_Ser_4_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Setembro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(4, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.SETEMBRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Outubro_A_Quantidade_De_Duodécimos_Deve_Ser_3_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Outubro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(3, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.OUTUBRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Novembro_A_Quantidade_De_Duodécimos_Deve_Ser_2_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Novembro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(2, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.NOVEMBRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Dezembro_A_Quantidade_De_Duodécimos_Deve_Ser_1_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Dezembro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(1, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.DEZEMBRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Tempo_De_Contribuição_E_O_Exercício_Da_Dívida_Seja_Maior_Ou_Igual_Ao_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Por_Tempo_De_Contribuição()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var criterioCobranca = _criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Por_tempo_de_contribuição, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.JANEIRO), acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Tempo_De_Contribuição_E_O_Exercício_Da_Dívida_Seja_Menor_Que_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Nulo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente - 1, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente - 1, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Idade_E_O_Exercício_Da_Dívida_Seja_Maior_Ou_Igual_Ao_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Por_Idade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .Criar();
            var criterioCobranca = _criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Por_idade, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.JANEIRO), acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Idade_E_O_Exercício_Da_Dívida_Seja_Menor_Que_O_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Nulo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente - 1, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente - 1, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Doença_Grave_E_O_Exercício_Da_Dívida_Seja_Maior_Ou_Igual_Ao_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Por_Doença_Grave()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE)
                .Criar();
            var criterioCobranca = _criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Portador_de_doença_grave, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.JANEIRO), acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_Em_Que_O_Profissional_Possua_Desconto_Por_Doença_Grave_E_O_Exercício_Da_Dívida_Seja_Menor_Que_O_Ano_Do_Início_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Nulo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(Today)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente - 1, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente - 1, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_Em_Que_O_Profissional_Seja_Sócio_Eireli_E_Sua_Empresa_Esteja_Em_Dia_Com_A_Anuidade_E_O_Exercício_Da_Dívida_Seja_Maior_Ou_Igual_Ao_Ano_Limite_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Empresário_Individual()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComNaturezaJuridicaID((int)new NaturezaJuridica().ObterNaturezasEireli().First())
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalSistema(profissional)
                .ComEmpresaSistema(empresaSistema)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var componenteEmpresa = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComProfissionalSistema(quadroTecnico.ProfissionalSistema)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            componenteEmpresa.PessoaJuridica = empresaSistema;
            empresaSistema.Componentes.Add(componenteEmpresa);
            profissional.Empresas.Add(quadroTecnico);
            var configuracaoModulo = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(ExercicioCorrente)
                .Criar();
            var criterioCobranca = _criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_empresário_individual);
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Empresário_individual, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.JANEIRO), acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Realizada_Em_Que_O_Profissional_Seja_Sócio_Eireli_E_Sua_Empresa_Esteja_Em_Dia_Com_A_Anuidade_E_O_Exercício_Da_Dívida_Seja_Menor_Que_O_Ano_Limite_Do_Desconto_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Nulo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComNaturezaJuridicaID((int)new NaturezaJuridica().ObterNaturezasEireli().First())
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalSistema(profissional)
                .ComEmpresaSistema(empresaSistema)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var componenteEmpresa = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComProfissionalSistema(quadroTecnico.ProfissionalSistema)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            componenteEmpresa.PessoaJuridica = empresaSistema;
            empresaSistema.Componentes.Add(componenteEmpresa);
            profissional.Empresas.Add(quadroTecnico);
            var configuracaoModulo = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(ExercicioCorrente)
                .Criar();
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioCorrente - 1, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidade(profissional, ExercicioCorrente - 1, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesProfissional.Last().TipoDescontoValorID);
        }
    }
}