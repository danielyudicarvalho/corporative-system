namespace Test.Logic.Modules.Service.Anuidade.Empresa.Reabilitacao
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade.Empresa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class GerarAnuidadeReabilitacaoRegistroTest : AnuidadeTestBase
    {
        private readonly decimal _duodecimoFaixa3 = ValorAnuidadeFaixa3 / 12;

        public GerarAnuidadeReabilitacaoRegistroTest()
        {
            renegociacaoAnuidadeService = new Mock<IRenegociacaoAnuidadeService>();

            GerarAnuidadeEmpresaService = new GeraAnuidadeEmpresaService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object, AnuidadeEmpresaService, renegociacaoAnuidadeService.Object, RepositorioEmpresaSistema.Object);
            ConfigurarMok();
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Janeiro_Gera_Anuidade_Com_Vinte_Porcento_De_Desconto()
        {
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa3, PorcentagemDescontoJaneiro);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorAnuidadeFaixa3, titulo.Valor, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(12, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.JANEIRO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Fevereiro_Gera_Anuidade_Com_Dez_Porcento_De_Desconto()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, EMes.FEVEREIRO);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(11, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.FEVEREIRO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Março_Gera_Anuidade_Com_Duodécimo_Março()
        {
            var esperado = decimal.Round(_duodecimoFaixa3 * 10, 2);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(10, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Abril_Gera_Anuidade_Com_Duodécimo_Abril()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 9);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(9, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.ABRIL, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Maio_Gera_Anuidade_Com_Duodécimo_Maio()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 8);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(8, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.MAIO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Junho_Gera_Anuidade_Com_Duodécimo_Junho()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 7);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(7, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.JUNHO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Julho_Gera_Anuidade_Com_Duodécimo_Julho()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 6);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(6, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.JULHO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Agosto_Gera_Anuidade_Com_Duodécimo_Agosto()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 5);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(5, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.AGOSTO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Setembro_Gera_Anuidade_Com_Duodécimo_Setembro()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 4);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(4, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.SETEMBRO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Outubro_Gera_Anuidade_Com_Duodécimo_Outubro()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 3);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(3, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.OUTUBRO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Novembro_Gera_Anuidade_Com_Duodécimo_Novembro()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 2);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(2, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.NOVEMBRO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Empresa_Dada_Uma_Empresa_Solicita_Reabilitação_Registro_Em_Dezembro_Gera_Anuidade_Com_Duodécimo_Dezembro()
        {
            var esperado = CalcularERetornarValorDuodecimo(ValorAnuidadeFaixa3, 1);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3), ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
            Assert.AreEqual(1, titulo.AnuidadesEmpresa.Last().QuantidadeDuodecimo);
            Assert.AreEqual(new DateTime(ExercicioCorrente, (int)EMes.DEZEMBRO, 1), titulo.AnuidadesEmpresa.Last().DataSolicitacao);
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Exercício_Corrente()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.Exercicio == ExercicioCorrente));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_O_Tipo_Da_Anuidade_Deve_Ser_Reabilitação_De_Registro()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Proporcional_de_Reabilitação, titulo.AnuidadesEmpresaAtivas.Last(a => a.Ano == ExercicioCorrente).TipoAnuidadeValorID);
        }

        [Test]
        public void Ao_Gerar_Anuidade_De_Reabilitação_De_Registro_A_Mesma_Nao_Deve_Possuir_Boleto_E_Sua_Parcela_Deve_Possuir_Vinculo_Com_As_Guias()
        {
            var empresa = EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa3);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeReabilitacaoRegistro(empresa, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.All(x => x.Boleto == null));
            Assert.True(titulo.AnuidadesEmpresaAtivas.All(x => x.ParcelasAtivas.All(c => c.Guias.Any())));
        }

        private void ConfigurarMok()
        {
            var criterio = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioCorrente, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7);
            criterio.AcrescimosDecrescimos.Remove(criterio.AcrescimosDecrescimos.First(c => c.DataFim.Month == 2));
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);
            RepositorioCriterio.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioCorrente, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa1));
        }
    }
}