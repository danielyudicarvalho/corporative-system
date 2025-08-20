namespace Test.Logic.Modules.Service.Anuidade.Profissional.Individual
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class GeraAnuidadeProfissionalTest
    {
        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Janeiro_A_Quantidade_De_Duodécimos_Deve_Ser_1_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Janeiro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(1, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JANEIRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Fevereiro_A_Quantidade_De_Duodécimos_Deve_Ser_2_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Fevereiro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(2, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.FEVEREIRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Março_A_Quantidade_De_Duodécimos_Deve_Ser_3_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Março()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(3, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.MARÇO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Abril_A_Quantidade_De_Duodécimos_Deve_Ser_4_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Abril()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(4, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.ABRIL, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Maio_A_Quantidade_De_Duodécimos_Deve_Ser_5_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Maio()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(5, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.MAIO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Junho_A_Quantidade_De_Duodécimos_Deve_Ser_6_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Junho()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(6, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JUNHO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Julho_A_Quantidade_De_Duodécimos_Deve_Ser_7_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Julho()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(7, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JULHO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Agosto_A_Quantidade_De_Duodécimos_Deve_Ser_8_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Agosto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(8, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.AGOSTO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Setembro_A_Quantidade_De_Duodécimos_Deve_Ser_9_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Setembro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(9, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.SETEMBRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Outubro_A_Quantidade_De_Duodécimos_Deve_Ser_10_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Outubro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(10, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.OUTUBRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Novembro_A_Quantidade_De_Duodécimos_Deve_Ser_11_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Novembro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(11, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.NOVEMBRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Dezembro_A_Quantidade_De_Duodécimos_Deve_Ser_12_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Dezembro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(12, titulo.AnuidadesProfissional.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.DEZEMBRO, 1), titulo.AnuidadesProfissional.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Dezembro_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeSuperior, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Novembro_O_Valor_Da_Anuidade_Deve_Ser_11_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 11), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Outubro_O_Valor_Da_Anuidade_Deve_Ser_10_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 10), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Setembro_O_Valor_Da_Anuidade_Deve_Ser_9_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 9), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Agosto_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 8), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Julho_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Junho_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 6), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Maio_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Abril_O_Valor_Da_Anuidade_Deve_Ser_4_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 4), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Março_O_Valor_Da_Anuidade_Deve_Ser_3_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 3), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Fevereiro_O_Valor_Da_Anuidade_Deve_Ser_2_Duodécimos_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 2), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Superior_Em_Janeiro_O_Valor_Da_Anuidade_Deve_Ser_1_Duodécimo_Do_Critério_De_Nível_Superior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, 1), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Dezembro_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeTecnico, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Novembro_O_Valor_Da_Anuidade_Deve_Ser_11_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 11), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Outubro_O_Valor_Da_Anuidade_Deve_Ser_10_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 10), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Setembro_O_Valor_Da_Anuidade_Deve_Ser_9_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 9), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Agosto_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 8), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Julho_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Junho_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 6), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Maio_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Abril_O_Valor_Da_Anuidade_Deve_Ser_4_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 4), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Março_O_Valor_Da_Anuidade_Deve_Ser_3_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 3), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Fevereiro_O_Valor_Da_Anuidade_Deve_Ser_2_Duodécimos_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 2), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_De_Um_Profissional_Nível_Técnico_Em_Janeiro_O_Valor_Da_Anuidade_Deve_Ser_1_Duodécimo_Do_Critério_De_Nível_Técnico()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobrancaFactory.CriterioCobrancaTecnico(ExercicioGeracaoAnuidade, ValorAnuidadeTecnico));

            var titulo = GerarAnuidadeProfissionalService.GerarDividaAnuidadeProporcional(profissional, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, 1), titulo.Valor);
        }
    }
}