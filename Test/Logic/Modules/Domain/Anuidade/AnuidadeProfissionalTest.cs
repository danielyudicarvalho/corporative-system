using Test.Logic.Builders.Cadastro;

namespace Test.Logic.Modules.Domain.Anuidade
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro;
    using NUnit.Framework;
    using Service.Anuidade;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [TestFixture]
    public class AnuidadeProfissionalTest : AnuidadeTestBase
    {
        private int ExercicioAnterior => ExercicioCorrente - 1;
        private DateTime DataVencida => new DateTime(ExercicioAnterior, 1, 1);
        private DateTime DataLimite => new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 31);
        private DateTime DataDoTeste => new DateTime(ExercicioCorrente, DateTime.Today.Month, DateTime.Today.Day);

        [Test]
        public void Dado_Um_Profissional_Sem_Anuidade_Obter_Data_Validade_Retornar_Data_Vencida()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();

            var data = profissional.ObterDataValidadeAnuidadeProfissional(DataDoTeste);

            Assert.AreEqual(DataVencida, data);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Primeira_Anuidade_Em_Aberto_Obter_Data_Validade_Retornar_Data_Vencida()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior, DateTime.Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var data = profissional.ObterDataValidadeAnuidadeProfissional(DataDoTeste);

            Assert.AreEqual(DataVencida, data);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Paga_Obter_Data_Validade_Retornar_Data_Trinta_E_Um_De_Marco_Do_Proximo_Ano()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var data = profissional.ObterDataValidadeAnuidadeProfissional(DataDoTeste);

            var dataEsperada = new DateTime(DataDoTeste.AddYears(1).Year,(int)EMes.MARÇO,31);

            Assert.AreEqual(dataEsperada, data);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Baixada_Manualmente_Obter_Data_Validade_Retornar_Data_De_Pagamento_Acrescida_de_Cinco_Dias()
        {

            var dataBaixa = DateTime.Today;
            var dataValidade = dataBaixa.AddDays(5);

            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioBaixadaManualmente(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior, dataBaixa)
                .Criar();

            var data = profissional.ObterDataValidadeAnuidadeProfissional(DataDoTeste);

            Assert.AreEqual(dataValidade, data);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Parcelada_Antes_31_03_Obter_Data_Validade_Do_Parcelamento()
        {
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComPagamentoIniciadoEmAberto(DateTime.Today)
                .ComTotalDeParcelas(2)
                .SendoDeParcelamento()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarAnuidade(anuidadeProfissional)
                .Criar();

            var esperado = profissional.AnuidadesProfissionalValidas.First(x => x.Ano == ExercicioCorrente).ObterProximaDataVencimento();

            var data = profissional.ObterDataValidadeAnuidadeProfissional(DateTime.Today);

            Assert.AreEqual(esperado, data);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Parcelada_Apos_31_03__Obter_Data_Validade_Retornar_A_Proxima_Data_De_Vencimento()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPagamentoIniciadoEmAberto(ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var data = profissional.ObterDataValidadeAnuidadeProfissional(new DateTime(ExercicioCorrente, 4, 1));

            var esperado = profissional.AnuidadesProfissionalValidas.FirstOrDefault(x => x.Ano == ExercicioCorrente)?.ObterProximaDataVencimento() ?? DataVencida;

            Assert.AreEqual(esperado, data);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Anterior_Pago_E_Obter_Data_Validade_Antes_De_31_03_Retornar_Data_Validade_31_03()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioAnterior, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var dataTeste = new DateTime(ExercicioCorrente, 2, 1);

            var data = profissional.ObterDataValidadeAnuidadeProfissional(dataTeste);

            var esperado = DataLimite;

            Assert.AreEqual(esperado, data);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Anterior_Parcelada_E_Obter_Data_Validade_Antes_De_31_03_Retornar_A_Proxima_Data_Vencimento()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPagamentoIniciadoEmAberto(ExercicioAnterior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var dataTeste = new DateTime(ExercicioCorrente, 2, 1);

            var esperado = profissional.AnuidadesProfissionalValidas.FirstOrDefault(x => x.Ano == ExercicioAnterior)?.ObterProximaDataVencimento() ?? DataVencida;

            var data = profissional.ObterDataValidadeAnuidadeProfissional(dataTeste);


            Assert.AreEqual(esperado, data);

        }

        [Test]
        public void Dado_Um_profissional_Com_Restrição_Que_Impede_Cobrança_De_Anuidade_Obter_Data_Trinta_E_Um_De_Marco_Do_Proximo_Ano()
        {
            var restricao = RestricaoBuilder.CriarUmaNovaRestricao()
                .ComRestricaoID(1)
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();

            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComRenegociacaoEmAberto(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.Restricoes.Add(restricao);

            var data = profissional.ObterDataValidadeAnuidadeProfissional(DataDoTeste);

            var dataEsperada = new DateTime(DataDoTeste.AddYears(1).Year, (int)EMes.MARÇO, 31);

            Assert.AreEqual(dataEsperada, data);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercício_Anterior_Parcelada_E_Obter_Data_Validade_Apos_31_03_Retornar_Data_Vencida()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPagamentoIniciadoEmAberto(ExercicioAnterior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var data = profissional.ObterDataValidadeAnuidadeProfissional(DataDoTeste);

            Assert.True(data < DateTime.Today);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Renegociação_De_Anuidade_Que_Não_Tenha_Pago_Nenhuma_Parcela_Não_Deve_Estar_Em_Dia_Com_A_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComRenegociacaoEmAberto(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComRenegociacaoEmAberto(ExercicioCorrente -1, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.EstaEmDiaComAnuidade();

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Restrição_De_Anuidade_Ativa_E_Que_Não_Tenha_Pago_Nenhuma_Parcela_Deve_Estar_Em_Dia_Com_A_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComRenegociacaoEmAberto(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var restricao = RestricaoBuilder.CriarUmaNovaRestricao()
                .ComRestricaoID(1)
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();


            profissional.Restricoes = new List<Restricao> { restricao };

            profissional.EstaEmDiaComAnuidade();

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_profissional_Com_Anuidade_Do_Exercício_Recebida_Do_Confea_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComAnuidadeRecebidaDoConfea(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.EstaEmDiaComAnuidade();

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_2_Anuidades_Do_Exercicio_Sendo_1_Quitada_E_Outra_Parcelada_E_Obter_Data_De_Validade_Retornar_A_Proxima_Data_Vencimento()
        {
            var anuidadeProfissionalParcelada = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComPagamentoIniciadoEmAberto(DateTime.Today)
                .ComTotalDeParcelas(2)
                .SendoDeParcelamento()
                .ComTipoAnuidade(ETipoAnuidade.Proporcional_de_Reabilitação)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarAnuidade(anuidadeProfissionalParcelada)
                .Criar();
            
            var esperado = profissional.ObterDataValidadeAnuidadeProfissional(DataDoTeste);

            var datas    = new List<DateTime>();

            foreach (var a in profissional.AnuidadesProfissionalValidas.Where(x => x.Ano == ExercicioCorrente && x.EhParcelamento))
                datas.Add(a?.ObterProximaDataVencimento() ?? DataVencida);

            Assert.AreEqual(esperado, datas.Min());
        }

        [Test]
        public void Dado_Um_profissional_Com_Anuidade_Do_Exercício_Tipo_Primeira_Anuidade_Em_Aberto_Nao_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var anuidadeProfissionalPrimeiraAnuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTotalDeParcelas(1)
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarAnuidade(anuidadeProfissionalPrimeiraAnuidadeEmAberto)
                .Criar();


            profissional.EstaEmDiaComAnuidade();

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_profissional_Com_Anuidade_Do_Exercício_Tipo_Primeira_Anuidade_Com_Parcelamento_Em_Dia_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var anuidadeProfissionalParcelada = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComPagamentoIniciadoEmAberto(DateTime.Today)
                .ComTotalDeParcelas(2)
                .SendoDeParcelamento()
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarAnuidade(anuidadeProfissionalParcelada)
                .Criar();

            profissional.EstaEmDiaComAnuidade();

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Com_Exercicio_Anterior_Quitado_E_Sem_Anuidade_Do_Exercicio_Atual_Gerada_Antes_De_01_04_Obter_Data_De_Validade_Retornar_31_03()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioAnterior, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var data = new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 01);

            var validade = profissional.ObterDataValidadeAnuidadeProfissional(data);

            Assert.AreEqual(DataLimite, validade);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Exercicio_Anterior_Quitado_E_Sem_Anuidade_Do_Exercicio_Atual_Gerada_Depois_De_31_03_Obter_Data_De_Validade_Retornar_Data_Vencida()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioAnterior, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var data = new DateTime(ExercicioCorrente, (int)EMes.ABRIL, 01);

            var validade = profissional.ObterDataValidadeAnuidadeProfissional(data);

            Assert.AreEqual(DataVencida, validade);
        }

        [Test]
        public void Dado_Um_Profissional_Com_Anuidade_Do_Exercicio_Anterior_Quitada_E_Exercicio_Atual_Parcelada_Obter_Data_De_Validade_Retornar_A_Proxima_Data_Vencimento()
        {
            var anuidadeProfissionalParcelada = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComPagamentoIniciadoEmAberto(DataDoTeste)
                .ComTotalDeParcelas(2)
                .SendoDeParcelamento()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRegistroNacionalProfissional("12345")
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(ExercicioAnterior, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarAnuidade(anuidadeProfissionalParcelada)
                .Criar();

            var esperado = profissional.AnuidadesProfissionalValidas.FirstOrDefault(x => x.Ano == ExercicioCorrente)?.ObterProximaDataVencimento() ?? DataVencida;

            var validade = profissional.ObterDataValidadeAnuidadeProfissional(DataDoTeste);

            Assert.AreEqual(esperado, validade);
        }
    }
}