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
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Agosto_A_Quantidade_De_Duodécimos_Deve_Ser_5_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Agosto()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(5, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.AGOSTO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_1_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa1, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_2_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa2, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_3_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_4_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa4, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_5_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa5, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_6_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa6, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_Diferente_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_7_O_Valor_Da_Anuidade_Deve_Ser_5_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Primeira_Anuidade, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa7, 5), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Agosto_A_Quantidade_De_Duodécimos_Deve_Ser_8_E_A_Data_Da_Solicitação_Deve_Ser_O_Primeiro_Dia_De_Agosto()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(8, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioGeracaoAnuidade, (int)EMes.AGOSTO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_1_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa1, 8), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_2_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa2, 8), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_3_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 8), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_4_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa4, 8), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_5_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa5, 8), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_6_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa6, 8), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Proporcional_De_Interrupção_Realizada_Em_Agosto_De_Uma_Empresa_De_Capital_Social_Na_Faixa_7_O_Valor_Da_Anuidade_Deve_Ser_8_Duodécimos_Do_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidadeProporcional(empresa, ETipoAnuidade.Proporcional_de_Interrupção, ExercicioGeracaoAnuidade, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa7, 8), titulo.Valor);
        }
    }
}