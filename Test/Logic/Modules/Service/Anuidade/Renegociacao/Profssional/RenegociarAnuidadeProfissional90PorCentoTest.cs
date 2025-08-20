namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Profssional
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
    public partial class RenegociarAnuidadeProfissional90PorCentoTest : BaseRenegociacaoProfissionalTest
    {
        [Test]
        public void Dada_Anuidade_Renegociada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Por_Idade_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Sem_10_Porcento_De_Desconto_Na_Anuidade_Do_Exercício_Sem_Multa_Em_Janeiro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(Today.AddYears(-6))
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), PorcentagemMulta);
            var valorExercicioCorrente = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var valorAnuidade = valorComMulta + valorExercicioCorrente;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto());
        }

        [Test]
        public void Dada_Anuidade_Renegociada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Por_Tempo_De_Contribuição_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Sem_5_Porcento_De_Desconto_Na_Anuidade_Do_Exercício_Sem_Multa_Em_Fevereiro()
        {

            var dataValidade =  Today.Month == EMes.FEVEREIRO.ToInt16() && Today.Day == 29 && !DateTime.IsLeapYear(ExercicioCorrente - 1) ?
                new DateTime(ExercicioCorrente - 1, Today.Month, 28) : new DateTime(ExercicioCorrente - 1, Today.Month, Today.Day);


            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(dataValidade)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), PorcentagemMulta);
            var valorExercicioCorrente = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var valorAnuidade = valorComMulta + valorExercicioCorrente;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade.ValorMenosDesconto(), valorAnuidade);
        }

        [Test]
        public void Dada_Anuidade_Renegociada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Sem_Direito_90_Porcento_Por_Idade_Ou_Tempo_De_Contribuição_O_Campo_AcrescimoDecrescimoID_Das_Guias_Não_Deve_Estar_Preenchido()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).All(g => g.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID != EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave));
        }

        [Test]
        public void Dada_Anuidade_Renegociada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Por_Idade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Idade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && x.Descricao == ETipoDataDeDescontoProfissional.POR_IDADE.Descricao())));
        }

        [Test]
        public void Dada_Anuidade_Renegociada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Por_Doença_Grave_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Doença_Grave()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && x.Descricao == ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE.Descricao())));
        }

        [Test]
        public void Dada_Anuidade_Renegociada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Por_Tempo_De_Contribuição_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Tempo_De_Contribuição()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && x.Descricao == ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO.Descricao())));
        }

        [Test]
        public void Dada_Anuidade_Renegociada_De_Um_Profissional_Com_Exercício_Anterior_Em_Aberto_Com_Direito_90_Porcento_Somente_No_Exercício_Da_Geração_Da_Anuidade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Do_Exercício_Anterior_Não_Devem_Estar_Preenchidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataInicioDesconto(new DateTime(ExercicioGeracaoAnuidade, Today.Month, Today.Day))
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var exercicioAnuidadeAnterior = ExercicioGeracaoAnuidade - 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMenorOuIgual(exercicioAnuidadeAnterior).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMenorOuIgual(ExercicioGeracaoAnuidade).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMenorOuIgual(exercicioAnuidadeAnterior).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID != EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave)));
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioGeracaoAnuidade).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && x.Descricao == ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO.Descricao())));
        }
    }
}