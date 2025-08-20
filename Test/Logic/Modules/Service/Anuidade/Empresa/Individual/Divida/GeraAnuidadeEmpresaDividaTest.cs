namespace Test.Logic.Modules.Service.Anuidade.Empresa.Individual
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro.Anuidade.Empresa;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Anuidade;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeraAnuidadeEmpresaTest
    {
        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_A_Empresa_Possua_Anuidade_Do_Exercício_Que_Foi_Cancelada_Por_Cobrança_Na_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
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
            var anuidadeCanceladaPorCobranca = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA)
                .Criar();
            empresa.AnuidadesEmpresa.Add(anuidadeCanceladaPorCobranca);

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioGeracaoAnuidade, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_A_Empresa_Possua_Anuidade_Do_Exercício_Que_Esteja_Em_Recuperação_De_Crédito_Deve_Retornar_Quebra_De_Regra()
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
            var anuidadeRecuperacaoCredito = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO)
                .Criar();
            empresa.AnuidadesEmpresa.Add(anuidadeRecuperacaoCredito);

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioGeracaoAnuidade, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_A_Empresa_Possua_Anuidade_Ativa_Para_O_Exercício_Da_Dívida_A_Ser_Gerada_Deve_Retornar_Quebra_De_Regra()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa1)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_A_Dívida_A_Ser_Gerada_Seja_Anterior_Ao_Registro_Da_Empresa_Deve_Retornar_Quebra_De_Regra()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataRegistro(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .ÉMatriz()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente - 1, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_Tipo_Da_Anuidade_Deve_Ser_Integral()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Integral, titulo.AnuidadesEmpresa.Last().TipoAnuidadeValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_Tipo_De_Critério_Da_Anuidade_Deve_Ser_Anuidade_PJ()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);


            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual((int)ETipoCriterioCobrancaAnuidade.Anuidade_PJ, titulo.TipoCriterioCobrancaID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_De_Uma_Empresa_De_Capital_Social_Na_Faixa_1_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);


            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa1, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_De_Uma_Empresa_De_Capital_Social_Na_Faixa_2_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);


            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa2, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_De_Uma_Empresa_De_Capital_Social_Na_Faixa_3_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa3, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_De_Uma_Empresa_De_Capital_Social_Na_Faixa_4_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa4, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_De_Uma_Empresa_De_Capital_Social_Na_Faixa_5_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);


            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa5, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_De_Uma_Empresa_De_Capital_Social_Na_Faixa_6_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);


            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa6, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_O_De_Uma_Empresa_De_Capital_Social_Na_Faixa_7_O_Valor_Da_Anuidade_Deve_Ser_O_Valor_Da_Faixa_Do_Capital_Social_Da_Empresa()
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

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);


            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa7, titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_A_Empresa_Seja_Matriz_Com_Junta_Comercial_Fora_Do_MS_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Por_Matriz_Com_Junta_Comercial_Fora_Do_MS()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComUnidadeFederativaCartorioJunta(EUF.PR)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var criterioCobranca = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS);
            var faixa = criterioCobranca.ObterFaixaPeloIntervalo(CapitalSocialFaixa7);

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS, titulo.AnuidadesEmpresa.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(faixa.Valor, acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_A_Empresa_Seja_Matriz_Com_Junta_Comercial_Dentro_Do_MS_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Nulo()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesEmpresa.Last().TipoDescontoValorID);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_A_Empresa_Seja_Filial_Com_Capital_Social_Informado_Na_Matriz_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Por_Matriz_Com_Junta_Comercial_Fora_Do_MS()
        {
            var matriz = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocialInformadoNaMatriz()
                .ComMatriz(matriz)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var criterioCobranca = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7);
            var acrescimoDecrescimoDesconto = criterioCobranca.AcrescimosDecrescimos.First(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS);
            var faixa = criterioCobranca.ObterFaixaPeloIntervalo(CapitalSocialFaixa7);

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz, titulo.AnuidadesEmpresa.Last().TipoDescontoValorID);
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(faixa.Valor, acrescimoDecrescimoDesconto.Porcentagem), titulo.Valor);
        }

        [Test]
        public void Dada_Geração_De_Dívida_De_Anuidade_Realizada_Em_Que_A_Empresa_Seja_Filial_Com_Capital_Social_Não_Informado_Na_Matriz_O_Tipo_De_Desconto_Da_Dívida_Deve_Ser_Por_Matriz_Com_Junta_Comercial_Fora_Do_MS()
        {
            var matriz = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ÉMatriz()
                .Criar();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ComMatriz(matriz)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarDividaAnuidade(empresa, ExercicioCorrente, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(null, titulo.AnuidadesEmpresa.Last().TipoDescontoValorID);
        }
    }
}