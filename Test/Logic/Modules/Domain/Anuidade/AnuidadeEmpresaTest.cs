using Test.Logic.Builders.Cadastro;

namespace Test.Logic.Modules.Domain.Anuidade
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro.Anuidade.Empresa;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using Service.Anuidade;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AnuidadeEmpresaTest : AnuidadeTestBase
    {
        [Test]
        public void Dado_Uma_Empresa_Com_Anuidade_Do_Exercício_Tipo_Primeira_Anuidade_Em_Aberto_Nao_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("1234")
                .ComRazaoSocial("Empresa")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioEmAberto(100, ExercicioCorrente)
                .Criar();

            empresa.AnuidadesEmpresa.Last().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            empresa.AnuidadesEmpresa.Last().DataPagamento = null;

            empresa.EstaEmDiaComAnuidade();

            Assert.False(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Empresa_Com_Anuidade_Do_Exercício_Tipo_Primeira_Anuidade_Quitada_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("1234")
                .ComRazaoSocial("Empresa")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioEmAberto(100, ExercicioCorrente)
                .Criar();

            empresa.AnuidadesEmpresa.Last().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            empresa.AnuidadesEmpresa.Last().DataPagamento = Today;
            empresa.AnuidadesEmpresa.Last().Parcelas.Last().DataPagamento = Today;
            empresa.AnuidadesEmpresa.Last().Parcelas.Last().ValorPago     = 100;

            empresa.EstaEmDiaComAnuidade();

            Assert.True(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Empresa_Com_Anuidade_Do_Exercício_Tipo_Primeira_Anuidade_Parcelamento_Em_Dia_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("1234")
                .ComRazaoSocial("Empresa")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPagamentoIniciadoEmAberto(ExercicioCorrente)
                .Criar();

            empresa.AnuidadesEmpresa.Last().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            empresa.AnuidadesEmpresa.Last().Parcelas.Last().DataVencimento = Today.AddDays(10);

            empresa.EstaEmDiaComAnuidade();

            Assert.True(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Empresa_Com_Anuidade_Do_Exercício_Tipo_Primeira_Anuidade_Parcelamento_Em_Atraso_Nao_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("1234")
                .ComRazaoSocial("Empresa")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPagamentoIniciadoEmAberto(ExercicioCorrente)
                .Criar();

            empresa.AnuidadesEmpresa.Last().TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            empresa.AnuidadesEmpresa.Last().Parcelas.Last().DataVencimento = Today.AddDays(-1);

            empresa.EstaEmDiaComAnuidade();

            Assert.False(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Empresa_Com_Anuidade_Do_Exercício_Tipo_Proporcional_Reabilitacao_Em_Aberto_Nao_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("1234")
                .ComRazaoSocial("Empresa")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioEmAberto(100, ExercicioCorrente)
                .Criar();

            empresa.AnuidadesEmpresa.Last().DataPagamento = null;
            empresa.AnuidadesEmpresa.Last().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;

            empresa.EstaEmDiaComAnuidade();

            Assert.False(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Empresa_Com_Anuidade_Do_Exercício_Tipo_Proporcional_Reabilitacao_Quitada_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("1234")
                .ComRazaoSocial("Empresa")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComAnuidadeDoExercicioEmAberto(100, ExercicioCorrente)
                .Criar();

            empresa.AnuidadesEmpresa.Last().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            empresa.AnuidadesEmpresa.Last().DataPagamento = Today;
            empresa.AnuidadesEmpresa.Last().Parcelas.Last().DataPagamento = Today;
            empresa.AnuidadesEmpresa.Last().Parcelas.Last().ValorPago = 100;

            empresa.EstaEmDiaComAnuidade();

            Assert.True(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Empresa_Com_Anuidade_Do_Exercício_Tipo_Proporcional_Reabilitacao_Parcelamento_Em_Dia_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("1234")
                .ComRazaoSocial("Empresa")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPagamentoIniciadoEmAberto(ExercicioCorrente)
                .Criar();

            empresa.AnuidadesEmpresa.Last().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            empresa.AnuidadesEmpresa.Last().Parcelas.Last().DataVencimento = Today.AddDays(10);

            empresa.EstaEmDiaComAnuidade();

            Assert.True(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Empresa_Com_Anuidade_Do_Exercício_Tipo_Proporcional_Reabilitacao_Parcelamento_Em_Atraso_Nao_Deve_Estar_Em_Dia_Com_Anuidade()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComNumeroRegistro("1234")
                .ComRazaoSocial("Empresa")
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPagamentoIniciadoEmAberto(ExercicioCorrente)
                .Criar();

            empresa.AnuidadesEmpresa.Last().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            empresa.AnuidadesEmpresa.Last().Parcelas.Last().DataVencimento = Today.AddDays(-1);

            empresa.EstaEmDiaComAnuidade();

            Assert.False(empresa.EhValido, empresa.ObterMensagensPorExtenso());
        }
    }
}