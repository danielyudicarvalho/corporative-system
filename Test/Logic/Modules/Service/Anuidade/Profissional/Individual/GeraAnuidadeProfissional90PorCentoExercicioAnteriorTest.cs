namespace Test.Logic.Modules.Service.Anuidade.Profissional.Individual
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeraAnuidadeProfissionalTest
    {
        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Por_Idade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Idade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && x.Descricao == ETipoDataDeDescontoProfissional.POR_IDADE.Descricao())));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Por_Doença_Grave_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Doença_Grave()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE)
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && x.Descricao == ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE.Descricao())));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Por_Tempo_De_Contribuição_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Tempo_De_Contribuição()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && x.Descricao == ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO.Descricao())));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Sem_Direito_90_Porcento_Por_Idade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Não_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Idade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).All(g => g.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID != EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Somente_No_Exercício_Da_Geração_Da_Anuidade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Do_Exercício_Anterior_Não_Devem_Estar_Preenchidos()
        {

            var dataDesc = Today.Month == EMes.FEVEREIRO.ToInt16() && Today.Day == 29 && !DateTime.IsLeapYear(ExercicioGeracaoAnuidade) ?
               new DateTime(ExercicioGeracaoAnuidade, Today.Month, 28) : new DateTime(ExercicioGeracaoAnuidade, Today.Month, Today.Day);


            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(dataDesc)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var exercicioAnuidadeAnterior = ExercicioGeracaoAnuidade - 1;
            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMenorOuIgual(exercicioAnuidadeAnterior).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMenorOuIgual(ExercicioGeracaoAnuidade).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMenorOuIgual(exercicioAnuidadeAnterior).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID != EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave)));
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioGeracaoAnuidade).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && x.Descricao == ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO.Descricao())));

        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Com_Desconto_No_Exercício_Anterior_Em_Janeiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), PorcentagemDesconto90PorCento);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Com_Desconto_No_Exercício_Anterior_Em_Fevereiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), PorcentagemDesconto90PorCento);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Com_Desconto_No_Exercício_Anterior_Em_Marco()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), PorcentagemDesconto90PorCento);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Com_Desconto_No_Exercício_Anterior_E_Com_Multa_No_Exercício_Atual_Apos_Marco()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), PorcentagemDesconto90PorCento);
            var valor = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Com_Desconto_No_Exercício_Anterior_Em_Dezembro_Para_Janeiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), PorcentagemDesconto90PorCento);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Sem_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Sem_Desconto_No_Exercício_Anterior_Em_Janeiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(DataUltimoDiaJaneiro)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Sem_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Sem_Desconto_No_Exercício_Anterior_Em_Fevereiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(DataUltimoDiaJaneiro)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Sem_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Sem_Desconto_No_Exercício_Anterior_Em_Marco()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(DataUltimoDiaJaneiro)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Sem_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Sem_Desconto_No_Exercício_Anterior_E_Com_Multa_No_Exercício_Atual_Apos_Marco()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valor = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta), PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(DataUltimoDiaJaneiro)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Profissional_Com_Direito_90_Porcento_Com_Exercício_Anterior_Em_Aberto_Sem_Direito_90_Porcento_No_Exercício_Anterior_Gerar_Anuidade_Individual_Sem_Desconto_No_Exercício_Anterior_Em_Dezembro_Para_Janeiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(DataUltimoDiaJaneiro)
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valor, anuidade.ValorMenosDesconto());
        }
    }
}