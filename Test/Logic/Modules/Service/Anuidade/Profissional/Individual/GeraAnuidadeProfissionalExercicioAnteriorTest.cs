using System;
using System.Linq;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Anuidade;
using NUnit.Framework;
using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;

namespace Test.Logic.Modules.Service.Anuidade.Profissional.Individual
{
    [TestFixture]
    public partial class GeraAnuidadeProfissionalTest
    {
        [Test]
        public void Dado_Profissional_Com_Debito_Maior_De_Tres_Exercicios_Não_Deve_Gerar_Anuidade_Individual()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComQuatroAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_ComRenegociacao_Em_aberto_Não_Deve_Gerar_Anuidade_Individual()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComRenegociacaoEmAberto(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

             var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DateTime.Now, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Profissional_Com_Exercício_Anterior_Em_Aberto_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_As_Anuidades_De_Renegociação_E_Do_Exercício_Corrente()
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
            Assert.True(anuidade.Guias.Any(g => g.Exercicio == ExercicioGeracaoAnuidade));
            Assert.True(anuidade.TitulosOrigem.All(to => anuidade.Guias.Any(g => g.Exercicio == to.DataVencimento?.Year)));
        }

        [Test]
        public void Dado_Profissional_Com_Exercício_Anterior_Em_Aberto_Gerar_Anuidade_Individual_Com_Desconto_De_15_Porcento_No_Exercício_Em_Janeiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valorEmJaneiro = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);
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
            Assert.AreEqual(valorExercicioAnterior + valorEmJaneiro, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercício_Anterior_De_Tecnico_Em_Aberto_Gerar_Anuidade_Individual_Não_Gerar_Em_Janeiro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercício_Anterior_Em_Aberto_Gerar_Anuidade_Individual_Com_Desconto_De_10_Porcento_No_Exercício_Em_Fevereiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valorEmFevereiro = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoFevereiro);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorEmFevereiro, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercício_Anterior_Em_Aberto_Gerar_Anuidade_Individual_Sem_Desconto_Em_Marco()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + ValorAnuidadeSuperior, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercício_Anterior_Em_Aberto_Gerar_Anuidade_Individual_Com_Multa_Em_Ambos_Exercício_Apos_Marco()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valorAposMarco = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorAposMarco, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercício_Anterior_Em_Aberto_Gerar_Anuidade_Individual_Com_Desconto_De_15_Porcento_No_Exercício_Em_Dezembro_Para_Janeiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valorEmJaneiro = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorEmJaneiro, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Anuidade_De_Renegociação_Os_Titulos_De_Origem_Devem_Estar_Com_A_Situação_Substituidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.TodosOsTitulosDeOrigemEstaoComASituacao(ESituacaoTitulo.SUBSTITUÍDO), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Registro_Sem_Anuidade_Do_Exercício_Anterior_Não_Deve_Gerar_Anuidade_Individual()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComUfRegistro(EUF.MS)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DateTime.Today, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Visto_Sem_Anuidade_Do_Exercício_Anterior_Deve_Gerar_Anuidade_Individual()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComUfRegistro(EUF.SP)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DateTime.Today, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Anuidade_De_Renegociação_O_Exercício_Da_Geracao_Deve_Estar_Na_Coleção_De_Titulos_de_Origem()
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
            Assert.True(anuidade.TitulosDeOrigemPossuiTituloComExercicio(ExercicioGeracaoAnuidade), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Anuidade_De_Renegociação_As_Anuidades_De_Origem_Devem_Estar_Com_A_Situação_Cancelada()
        {
            var anuidadeProfissional = new AnuidadeProfissional();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidadeProfissional.TodasAsAnuidadesDeOrigemEstaoComASituacao(ESituacaoAnuidade.CANCELADA, anuidade.TitulosOrigem.Where(to => to.Guias.Any()).Select(to => to.AnuidadesProfissional.Last())), anuidadeProfissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Anuidade_De_Renegociação_Deve_Ter_Anuidades_De_Origem()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.TitulosOrigem.Any(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Anuidade_De_Renegociação_O_Tipo_Do_Critério_Deve_Ser_Do_Tipo_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(anuidade.EnumTipoCriterioCobrancaID, ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Sem_Anuidade_Gerada_Do_Exercício_Anterior_Gera_Anuidade_Não_E_Permitido_Gerar_Anuidade_Do_Exercício_Anterior()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente - 2, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioCorrente - 1, DateTime.Today, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Que_Possua_Anuidade_Em_Aberto_Do_Exercício_Anterior_Ao_Exercício_Corrente_E_Não_Possua_Anuidade_Do_Exercício_Corrente_Não_Deve_Permitir_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade - 2, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Que_Possua_Anuidade_Em_Aberto_Sem_TituloID_Não_Deve_Permitir_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            profissional.AnuidadesProfissionalValidas.ToList().ForEach(a =>
            {
                a.Titulo = null;
                a.TituloID = null;
            });

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Profissional_Com_Exercício_Anterior_Em_Aberto_O_Campo_AcrescimoDecrescimoID_Das_Guias_De_Multa_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Multa()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var acrescimoMulta = _criterioCobrancaFactory.CriterioCobrancaSuperior(ExercicioGeracaoAnuidade, ValorAnuidadeSuperior).ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeIndividual(profissional, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue && g.AcrescimoDecrescimoID == acrescimoMulta.AcrescimoDecrescimoID));
        }
    }
}