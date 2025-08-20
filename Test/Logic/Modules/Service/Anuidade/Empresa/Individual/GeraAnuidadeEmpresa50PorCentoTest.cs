namespace Test.Logic.Modules.Service.Anuidade.Empresa.Individual
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Anuidade;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeraAnuidadeEmpresaTest
    {
        [Test]
        public void Dada_Empresa_Que_Tenha_O_Campo_Teve_Desconto_Primeiro_Registro_Preenchido_Como_Verdadeiro_Deve_Gerar_Anuidade_Com_50_Porcento_De_Desconto()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa7)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComUnidadeFederativaCartorioJunta(EUF.ES)
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento), titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Que_Utilize_Capital_Social_Da_Matriz_Deve_Gerar_Anuidade_Com_50_Porcento_De_Desconto()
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
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa7)
                .ComMatriz(matriz)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocialInformadoNaMatriz()
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, Now, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento), titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Matriz_Com_UF_Junta_Comercial_Fora_De_MS_Deve_Gerar_Anuidade_Com_50_Porcento_De_Desconto_Em_Janeiro()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa7)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComUnidadeFederativaCartorioJunta(EUF.ES)
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento), PorcentagemDescontoJaneiro), titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Que_Utilize_Capital_Social_Da_Matriz_Deve_Gerar_Anuidade_Com_50_Porcento_De_Desconto_Em_Janeiro()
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
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa7)
                .ComMatriz(matriz)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocialInformadoNaMatriz()
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento), PorcentagemDescontoJaneiro), titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Uma_Empresa_Que_Tenha_Junta_Comercial_Fora_MS_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Matriz_Com_Junta_Comercial_Fora_Do_MS()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa7)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComUnidadeFederativaCartorioJunta(EUF.ES)
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && g.Descricao == ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Uma_Empresa_Que_Seja_Filial_Com_Capital_Social_Da_Matriz_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Filial_Com_Capital_Social_Informado_Na_Matriz()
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
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa7)
                .ComMatriz(matriz)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocialInformadoNaMatriz()
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && g.Descricao == ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz.Descricao()));
        }
    }
}