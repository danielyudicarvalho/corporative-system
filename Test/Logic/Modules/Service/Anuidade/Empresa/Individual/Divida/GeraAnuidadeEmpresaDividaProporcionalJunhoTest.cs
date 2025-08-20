namespace Test.Logic.Modules.Service.Anuidade.Empresa.Individual
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class GeraAnuidadeEmpresaTest
    {
        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_A_Quantidade_De_Duodécimos_Deve_Ser_7_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Junho()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(7, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JUNHO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_1_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa1, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_2_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa2)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa2, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_3_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa3)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_4_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa4)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa4, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_5_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa5)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa5, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_6_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa6)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa6, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_7_O_Valor_Da_Anuidade_Deve_Ser_7_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa7, 7), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Junho_A_Quantidade_De_Duodécimos_Deve_Ser_6_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Junho()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(6, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.JUNHO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_1_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa1, 6), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_2_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa2)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa2, 6), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_3_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa3)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 6), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_4_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa4)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa4, 6), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_5_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa5)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa5, 6), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_6_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa6)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa6, 6), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Junho_De_Uma_Empresa_De_Capital_Social_Na_Faixa_7_O_Valor_Da_Anuidade_Deve_Ser_6_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa7, 6), titulo.Valor);
        }
    }
}