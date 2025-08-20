namespace Test.Logic.Modules.Service.Anuidade.Empresa.Reabilitacao
{
    using global::Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Anuidade;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class GerarAnuidadeReabilitacaoRegistroTest
    {
        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Janeiro_Tem_Junta_Comercial_Fora_MS_Gera_Anuidade_50_Com_Vinte_Porcento_De_Desconto()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3);
            empresa.UnidadeFederativaCartorioJuntaID = EUF.PR;
            var esperado = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa3, PorcentagemDesconto50PorCento), PorcentagemDescontoJaneiro);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa3, PorcentagemDesconto50PorCento), titulo.Valor, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Janeiro_E_Utiliza_Capital_Social_Da_Matriz_Gera_Anuidade_50_Com_Vinte_Porcento_De_Desconto()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaFilialSemCapitalSocial(CapitalSocialFaixa3);
            var esperado = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa3, PorcentagemDesconto50PorCento), PorcentagemDescontoJaneiro);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa3, PorcentagemDesconto50PorCento), titulo.Valor, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Fevereiro_Tem_Junta_Comercial_Fora_MS_Gera_Anuidade_50_Com_Dez_Porcento_De_Desconto()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3);
            empresa.UnidadeFederativaCartorioJuntaID = EUF.PR;
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa3, PorcentagemDesconto50PorCento);
            var esperado = CalcularERetornarValorDuodecimo(valor, EMes.FEVEREIRO);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(empresa, ExercicioCorrente, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Fevereiro_E_Utiliza_Capital_Social_Da_Matriz_Gera_Anuidade_50_Com_Dez_Porcento_De_Desconto()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaFilialSemCapitalSocial(CapitalSocialFaixa3);
            var valor = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa3, PorcentagemDesconto50PorCento);
            var esperado = CalcularERetornarValorDuodecimo(valor, EMes.FEVEREIRO);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(empresa, ExercicioCorrente, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Uma_Empresa_Que_Tenha_Junta_Comercial_Fora_MS_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Matriz_Com_Junta_Comercial_Fora_Do_MS()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3);
            empresa.UnidadeFederativaCartorioJuntaID = EUF.PR;

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && g.Descricao == ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Uma_Empresa_Que_Seja_Filial_Com_Capital_Social_Da_Matriz_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Filial_Com_Capital_Social_Informado_Na_Matriz()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaFilialSemCapitalSocial(CapitalSocialFaixa3);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && g.Descricao == ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz.Descricao()));
        }
    }
}