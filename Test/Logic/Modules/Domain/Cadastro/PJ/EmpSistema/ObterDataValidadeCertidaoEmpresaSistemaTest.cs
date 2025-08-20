using Test.Logic.Builders.Cadastro;

namespace Test.Logic.Modules.Domain.Cadastro.PJ.EmpSistema
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro.Anuidade.Empresa;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using static System.DateTime;

    [TestFixture]
    public class ObterDataValidadeCertidaoEmpresaSistemaTest
    {
        private readonly int _exercicioCorrente = Today.Year;
        private readonly int _exercicioAnterior = Today.Year - 1;
        private readonly decimal _valorAnuidadeFaixa1 = new decimal(509.91);
        private readonly DateTime _dataVencida = new DateTime(Today.Year - 1, 1, 1);
        private readonly DateTime _dataLimite = new DateTime(Today.Year, (int)EMes.MARÇO, 31);
        private readonly DateTime _dataDoTeste = new DateTime(Today.Year, Today.Month, Today.Day);
        private readonly DateTime _dataUltimoDiaMarcoAnoSubsequente = new DateTime(Today.AddYears(1).Year, (int)EMes.MARÇO, 1).LastDayOfMonth();

        [Test]
        public void Dada_Uma_Empresa_Sem_Anuidade_Obter_Data_Validade_Retornar_Data_Vencida()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .Criar();

            var data = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.AreEqual(_dataVencida, data);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Primeira_Anuidade_Em_Aberto_Obter_Data_Validade_Retornar_Data_Vencida()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComAnuidadePrimeiraAnuidadeEmAberto(_valorAnuidadeFaixa1, _exercicioCorrente)
                .Criar();

            var data = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.AreEqual(_dataVencida, data);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Do_Exercício_Paga_Obter_Data_Validade_Retornar_Data_Sendo_O_Último_Dia_Do_Mês_De_Março_Do_Ano_Subsequente()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComAnuidadeDoExercicioQuitada(_exercicioCorrente, _valorAnuidadeFaixa1)
                .Criar();

            var data = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.True(data.HasValue);
            Assert.AreEqual(_dataUltimoDiaMarcoAnoSubsequente, data.Value.Date);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Do_Exercício_Baixada_Manualmente_Obter_Data_Validade_Retornar_Data_De_Pagamento_Acrecida_de_Cinco_Dias()
        {
            var dataBaixa = Today;
            var dataValidade = dataBaixa.AddDays(5);
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComAnuidadeDoExercicioQuitadaManualmente(_exercicioCorrente, _valorAnuidadeFaixa1, dataBaixa)
                .Criar();

            var data = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.AreEqual(dataValidade, data);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Do_Exercício_Parcelada_Obter_Data_Validade_Do_Parcelamento()
        {
            var anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAno(_exercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComPagamentoIniciadoEmAberto(Today)
                .ComTotalDeParcelas(2)
                .SendoDeParcelamento()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .AdicionarAnuidade(anuidadeEmpresa)
                .Criar();
            var esperado = empresaSistema.AnuidadesEmpresaValidas.First(x => x.Ano == _exercicioCorrente).ObterProximaDataVencimento();

            var data = empresaSistema.ObterDataValidadeParaCertidao(Today);

            Assert.AreEqual(esperado, data);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Do_Exercício_Parcelada_Obter_Data_Validade_Apos_31_03_Retornar_A_Proxima_Data_De_Vencimento()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPagamentoIniciadoEmAberto(_exercicioCorrente)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .Criar();
            var esperado = empresaSistema.AnuidadesEmpresaValidas.FirstOrDefault(x => x.Ano == _exercicioCorrente)?.ObterProximaDataVencimento() ?? _dataVencida;

            var data = empresaSistema.ObterDataValidadeParaCertidao(new DateTime(_exercicioCorrente, 4, 1));

            Assert.AreEqual(esperado, data);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Do_Exercício_Anterior_Pago_E_Obter_Data_Validade_Antes_De_31_03_Retornar_Data_Validade_31_03()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComAnuidadeDoExercicioQuitada(_exercicioAnterior, _valorAnuidadeFaixa1)
                .Criar();
            var dataTeste = new DateTime(_exercicioCorrente, 2, 1);
            var esperado = _dataLimite;

            var data = empresaSistema.ObterDataValidadeParaCertidao(dataTeste);

            Assert.AreEqual(esperado, data);
        }

        [Test]
        public void Dada_Uma_Empresa_Em_Que_O_Tipo_Da_PJ_Seja_Diferente_De_Empresa_Privada_Ou_Empresa_Especial_Retornar_Data_Sendo_O_Último_Dia_Do_Mês_De_Março_Do_Ano_Subsequente()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Revenda_de_Agrotóxico)
                .ComAnuidadeDoExercicioQuitada(_exercicioAnterior, _valorAnuidadeFaixa1)
                .Criar();

            var data = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.True(data.HasValue);
            Assert.AreEqual(_dataUltimoDiaMarcoAnoSubsequente, data.Value.Date);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Do_Exercício_Anterior_Parcelada_E_Obter_Data_Validade_Antes_De_31_03_Retornar_A_Proxima_Data_Vencimento()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComPagamentoIniciadoEmAberto(_exercicioAnterior)
                .Criar();
            var dataTeste = new DateTime(_exercicioCorrente, 2, 1);
            var esperado = empresaSistema.AnuidadesEmpresaValidas.FirstOrDefault(x => x.Ano == _exercicioAnterior)?.ObterProximaDataVencimento() ?? _dataVencida;

            var data = empresaSistema.ObterDataValidadeParaCertidao(dataTeste);

            Assert.AreEqual(esperado, data);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Do_Exercício_Anterior_Parcelada_E_Obter_Data_Validade_Apos_31_03_Retornar_Data_Vencida()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPagamentoIniciadoEmAberto(_exercicioAnterior)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .Criar();

            var data = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.True(data < Today);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Restrição_Que_Impede_Cobrança_De_Anuidade_Retornar_Data_Sendo_O_Último_Dia_Do_Mês_De_Março_Do_Ano_Subsequente()
        {
            var restricao = RestricaoBuilder.CriarUmaNovaRestricao()
                .ComRestricaoID(1)
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPagamentoIniciadoEmAberto(_exercicioAnterior)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .Criar();
            empresaSistema.Restricoes.Add(restricao);

            var data = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.True(data.HasValue);
            Assert.AreEqual(_dataUltimoDiaMarcoAnoSubsequente, data.Value.Date);
        }

        [Test]
        public void Dada_Uma_Empresa_Que_Seja_Visto_Licitação_Retornar_Data_Sendo_A_Data_De_Validade_Da_Empresa()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPagamentoIniciadoEmAberto(_exercicioAnterior)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.VISTO_LICITAÇÃO)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComDataValidadeVisto(Today.AddMonths(1))
                .Criar();

            var data = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.True(data.HasValue);
            Assert.AreEqual(empresaSistema.DataValidadeVisto, data);
        }

        [Test]
        public void Dada_Uma_Empresa_Que_Seja_Visto_Obra_Serviço_Retornar_Data_Sendo_A_Data_De_Validade_Da_Empresa()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPagamentoIniciadoEmAberto(_exercicioAnterior)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComDataValidadeVisto(Today.AddMonths(1))
                .Criar();

            var data = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.True(data.HasValue);
            Assert.AreEqual(empresaSistema.DataValidadeVisto, data);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_2_Anuidades_Do_Exercicio_Sendo_1_Quitada_E_Outra_Parcelada_E_Obter_Data_De_Validade_Retornar_A_Proxima_Data_Vencimento()
        {
            var anuidadeEmpresaParcelada = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAno(_exercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComPagamentoIniciadoEmAberto(Today)
                .ComTotalDeParcelas(2)
                .SendoDeParcelamento()
                .ComTipoAnuidade(ETipoAnuidade.Proporcional_de_Interrupção)
                .Criar();

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComAnuidadeDoExercicioQuitada(_exercicioCorrente, _valorAnuidadeFaixa1)
                .AdicionarAnuidade(anuidadeEmpresaParcelada)
                .Criar();

            var esperado = empresaSistema.ObterDataValidadeParaCertidao(Today);

            var datas = new List<DateTime>();

            foreach (var a in empresaSistema.AnuidadesEmpresaValidas.Where(x => x.Ano == _exercicioCorrente && x.EhParcelamento))
                datas.Add(a?.ObterProximaDataVencimento() ?? _dataVencida);

            Assert.AreEqual(esperado, datas.Min());
        }

        [Test]
        public void Dado_Uma_Empresa_Com_Exercicio_Anterior_Quitado_E_Sem_Anuidade_Do_Exercicio_Atual_Gerada_Antes_De_01_04_Obter_Data_De_Validade_Retornar_31_03()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComAnuidadeDoExercicioQuitada(_exercicioAnterior, _valorAnuidadeFaixa1)
                .Criar();

            var data = new DateTime(_exercicioCorrente, (int)EMes.MARÇO, 01);

            var validade = empresaSistema.ObterDataValidadeParaCertidao(data);

            Assert.AreEqual(_dataLimite, validade);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Exercicio_Anterior_Quitado_E_Sem_Anuidade_Do_Exercicio_Atual_Gerada_Depois_De_31_03_Obter_Data_De_Validade_Retornar_Data_Vencida()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComAnuidadeDoExercicioQuitada(_exercicioAnterior, _valorAnuidadeFaixa1)
                .Criar();

            var data = new DateTime(_exercicioCorrente, (int)EMes.ABRIL, 01);

            var validade = empresaSistema.ObterDataValidadeParaCertidao(data);

            Assert.AreEqual(_dataVencida, validade);
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Do_Exercicio_Anterior_Quitada_E_Exercicio_Atual_Parcelada_Obter_Data_De_Validade_Retornar_A_Proxima_Data_Vencimento()
        {
            var anuidadeEmpresaParcelada = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAno(_exercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComPagamentoIniciadoEmAberto(Today)
                .ComTotalDeParcelas(2)
                .SendoDeParcelamento()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .Criar();

            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComAnuidadeDoExercicioQuitada(_exercicioAnterior, _valorAnuidadeFaixa1)
                .AdicionarAnuidade(anuidadeEmpresaParcelada)
                .Criar();

            var esperado = empresaSistema.AnuidadesEmpresaValidas.FirstOrDefault(x => x.Ano == _exercicioCorrente)?.ObterProximaDataVencimento() ?? _dataVencida;

            var validade = empresaSistema.ObterDataValidadeParaCertidao(_dataDoTeste);

            Assert.AreEqual(esperado, validade);
        }
    }
}