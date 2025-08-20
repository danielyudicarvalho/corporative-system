using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Anuidade;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Financeiro;
using NUnit.Framework;
using System.Linq;
using Test.Logic.Builders.Cadastro.PessoaJuridica.EmpresaSistema;

namespace Test.Logic.Modules.Service.Anuidade.Empresa.Individual
{
    [TestFixture]
    public partial class GeraAnuidadeEmpresaTest
    {
        [Test]
        public void Empresa_GerarAnuidade50PorCentoParaMatrizComUFJuntaComercialForaMSComExercicioAnteriorAbertoEmJaneiro()
        {
            var empresaDebito = EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade);
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa7);
            empresa.AnuidadesEmpresa = empresaDebito.AnuidadesEmpresa;
            empresa.UnidadeFederativaCartorioJuntaID = EUF.ES;
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa7, PorcentagemMulta), PorcentagemDesconto50PorCento);
            var valorEmJaneiro = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento), PorcentagemDescontoJaneiro);
            var valorTotal = decimal.Round(valorExercicioAnterior + valorEmJaneiro, 2);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorTotal, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.All(x=>x.Boleto == null));
        }

        [Test]
        public void Empresa_GerarAnuidade50PorCentoParaParaFilialQueUtilizaCapitalDaMatrizComExercicioAnteriorAbertoEmJaneiro()
        {
            var empresaDebito = EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade);
            var empresa = EmpresaSistemaFactory.GeraEmpresaFilialSemCapitalSocial(CapitalSocialFaixa7);
            empresa.AnuidadesEmpresa = empresaDebito.AnuidadesEmpresa;
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa7, PorcentagemMulta), PorcentagemDesconto50PorCento);
            var valorEmJaneiro = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento), PorcentagemDescontoJaneiro);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorEmJaneiro, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.All(x => x.Boleto == null));
        }

        [Test]
        public void Empresa_GerarAnuidade50PorCentoParaMatrizComUFJuntaComercialForaMSComExercicioAnteriorAbertoEmFevereiro()
        {
            var empresaDebito = EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade);
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa7);
            empresa.AnuidadesEmpresa = empresaDebito.AnuidadesEmpresa;
            empresa.UnidadeFederativaCartorioJuntaID = EUF.ES;
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa7, PorcentagemMulta), PorcentagemDesconto50PorCento);
            var valorEmFevereiro = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento), PorcentagemDescontoFevereiro);
            var valorTotal = decimal.Round(valorExercicioAnterior + valorEmFevereiro, 2);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorTotal, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.All(x => x.Boleto == null));
        }

        [Test]
        public void Empresa_GerarAnuidade50PorCentoParaParaFilialQueUtilizaCapitalDaMatrizComExercicioAnteriorAbertoEmFevereiro()
        {
            var empresaDebito = EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade);
            var empresa = EmpresaSistemaFactory.GeraEmpresaFilialSemCapitalSocial(CapitalSocialFaixa7);
            empresa.AnuidadesEmpresa = empresaDebito.AnuidadesEmpresa;
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa7, PorcentagemMulta), PorcentagemDesconto50PorCento);
            var valorEmFevereiro = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento), PorcentagemDescontoFevereiro);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorEmFevereiro, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.All(x => x.Boleto == null));
        }

        [Test]
        public void Empresa_GerarAnuidade50PorCentoParaMatrizComUFJuntaComercialForaMSComExercicioAnteriorAbertoEmMarco()
        {
            var empresaDebito = EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade);
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa7);
            empresa.AnuidadesEmpresa = empresaDebito.AnuidadesEmpresa;
            empresa.UnidadeFederativaCartorioJuntaID = EUF.ES;
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa7, PorcentagemMulta), PorcentagemDesconto50PorCento);
            var valorMarco = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorMarco + valorExercicioAnterior, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.All(x => x.Boleto == null));
        }

        [Test]
        public void Empresa_GerarAnuidade50PorCentoParaParaFilialQueUtilizaCapitalDaMatrizComExercicioAnteriorAbertoEmMarco()
        {
            var empresaDebito = EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade);
            var empresa = EmpresaSistemaFactory.GeraEmpresaFilialSemCapitalSocial(CapitalSocialFaixa7);
            empresa.AnuidadesEmpresa = empresaDebito.AnuidadesEmpresa;
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa7, PorcentagemMulta), PorcentagemDesconto50PorCento);
            var valorMarco = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa7, PorcentagemDesconto50PorCento);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorMarco, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.All(x => x.Boleto == null));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Uma_Empresa_Que_Tenha_Junta_Comercial_Fora_MS_E_Que_Possua_Exercícios_Anteriores_Em_Aberto_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Matriz_Com_Junta_Comercial_Fora_Do_MS()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeFaixa7, ExercicioCorrente)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComUnidadeFederativaCartorioJunta(EUF.ES)
                .Criar();

            var anuidade = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && x.Descricao == ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS.Descricao())));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Uma_Empresa_Que_Seja_Filial_Com_Capital_Social_Da_Matriz_E_Que_Possua_Exercícios_Anteriores_Em_Aberto_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Filial_Com_Capital_Social_Informado_Na_Matriz()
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
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeFaixa7, ExercicioCorrente)
                .ComMatriz(matriz)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocialInformadoNaMatriz()
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var anuidade = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && x.Descricao == ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz.Descricao())));
        }
    }
}