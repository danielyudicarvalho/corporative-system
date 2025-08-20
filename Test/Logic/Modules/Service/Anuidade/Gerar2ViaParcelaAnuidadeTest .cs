namespace Test.Logic.Modules.Service.Anuidade
{
    using Test.Logic.Builders.Financeiro.Anuidade.Empresa;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class Gerar2ViaParcelaAnuidadeTest : AnuidadeTestBase
    {
        private readonly IParcelarAnuidadeServiceTest parcelarAnuidadeService;
        private const int TituloID = 1;
        private const int BoletoID = 1;
        private const int parcela = 1;
        private const decimal ValorInpc = 3.6m;

        public Gerar2ViaParcelaAnuidadeTest()
        {

            InpcService.Setup(x => x.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(ValorInpc);

            parcelarAnuidadeService = new ParcelarAnuidadeService(RepositorioTituloFinanceiro.Object, BoletoService, AnuidadeProfissionalService, AnuidadeEmpresaService, InpcService.Object, RepositorioFeriado.Object);
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_O_Titulo_Não_Existir_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(0, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_O_Titulo_Não_For_De_Anuidade_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloParcelamentoValido();
            tituloBD.AnuidadesProfissional.Clear();
            tituloBD.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.ART_Cargo_ou_Função;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_O_Titulo_Não_For_De_Parcelamento_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloParcelamentoValido();
            tituloBD.TotalParcelas = 1;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_O_Titulo_For_De_Anuidade_Proporcional_De_Interrupcao_PF_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloParcelamentoValido();
            tituloBD.AnuidadesProfissionalAtivas.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_A_Parcela_Informada_Não_Existir_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloParcelamentoValido();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, 5, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_Existir_Boleto_Que_Nao_Esta_Vencido_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloParcelamentoValido();
            tituloBD.GuiasAtivas.First(x => x.NumeroParcela == parcela).Boleto.DataVencimento = Today;

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_O_Critério_Não_Permitir_2ª_Via_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloParcelamentoValido();
            tituloBD.Guias.First(x => x.BoletoID == BoletoID).Boleto.Guias.First().Titulo.TipoCriterioCobranca.PodeGerarSegundaViaBoleto = false;
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_O_Critério_Não_Não_Possuir_Acrescimo_De_Multa_Moratória_2ª_Via_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloParcelamentoValido();
            tituloBD.Guias.First(x => x.BoletoID == BoletoID).Boleto.Guias.First().CriterioCobranca.AcrescimosDecrescimos.Remove(tituloBD.Guias.First().CriterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via));
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_O_Critério_Não_Não_Possuir_Acrescimo_De_Recálculo_INPC_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloParcelamentoValido();
            tituloBD.Guias.First(x => x.BoletoID == BoletoID).Boleto.Guias.First().CriterioCobranca.AcrescimosDecrescimos.Remove(tituloBD.Guias.First().CriterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC));
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_O_Critério_Não_Não_Possuir_Acrescimo_De_Juros_Mora_2ª_Via_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloParcelamentoValido();
            tituloBD.Guias.First(x => x.BoletoID == BoletoID).Boleto.Guias.First().CriterioCobranca.AcrescimosDecrescimos.Remove(tituloBD.Guias.First().CriterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via));
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_A_Anuidade_Nao_Possuir_A_Parcela_Ativa()
        {
            var tituloBD = TituloParcelamentoValido();
            tituloBD.AnuidadesProfissionalAtivas.First().Parcelas.Clear();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_Atender_Todas_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var tituloBD = TituloParcelamentoValido();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_As_Guias_Anterior_Devem_Estar_Substituídas()
        {
            var tituloBD = TituloParcelamentoValido();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).Any());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_As_Guias_O_Valor_Das_Guias_Originais_Devem_Estar_Presentes_Na_Segunda_Via()
        {
            var tituloBD = TituloParcelamentoValido();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).All(x=> titulo.GuiasAtivas.Any(c=> c.NumeroParcela == parcela && c.Valor == x.Valor)));
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_As_Guias_O_Valor_Das_Guias_Originais_Devem_Estar_Presentes_Na_Segunda_Via_Exceto_O_Valor_De_INPC()
        {
            var tituloBD = TituloParcelamentoValido();

            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                
                .Criar();
            var criterioINPC = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.INPC_PF)
                .Criar();
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioINPC)
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(Today.AddDays(100))
                .ComDataInicio(Today.AddDays(-10))
                .ComPorcentagem(6)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .Criar();

            var guiaINP = GuiaBuilder.CriarUmaGuia()
                .ComGuiaID(99)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComValor(17)
                .ComCriterioCobranca(criterioINPC)
                .ComAcrescimoDecrescimo(acrescimoDecrescimoINPC)
                .ComNumeroDeParcela(parcela)
                .Criar();

            tituloBD.Guias.Add(guiaINP);

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).Any(x => titulo.GuiasAtivas.Any(c => c.NumeroParcela == parcela && c.Valor == x.Valor)));
            Assert.False(titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any(x => x.Valor == guiaINP.Valor));
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_A_Mesma_Possuir_Uma_Guia_De_Recalculo_De_INPC_No_Boleto_Original_Deve_Retornar_Sucesso()
        {
            var tituloBD = TituloParcelamentoValido();

            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)

                .Criar();
            var criterioINPC = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.INPC_PF)
                .Criar();
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioINPC)
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(Today.AddDays(100))
                .ComDataInicio(Today.AddDays(-10))
                .ComPorcentagem(6)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .Criar();

            var guiaINP = GuiaBuilder.CriarUmaGuia()
                .ComGuiaID(99)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComValor(17)
                .ComCriterioCobranca(criterioINPC)
                .ComAcrescimoDecrescimo(acrescimoDecrescimoINPC)
                .ComNumeroDeParcela(parcela)
                .Criar();

            tituloBD.GuiasAtivas.First(x => x.NumeroParcela == parcela).Boleto.Guias.Add(guiaINP);
            tituloBD.Guias.Add(guiaINP);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_O_Boleto_Anterior_Deve_Estar_Substituido()
        {
            var tituloBD = TituloParcelamentoValido();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.SUBSTITUÍDO, titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().Boleto.SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_Por_Parcela_O_Novo_Boleto_Deve_Estar_Com_A_Situação_Pendente()
        {
            var tituloBD = TituloParcelamentoValido();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.PENDENTE, titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().BoletoSubstituto.SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_Do_Boleto_Em_Que_O_Boleto_Já_Tenha_Vencido_A_Data_De_Vencimento_Do_Novo_Boleto_Deve_Ser_O_Dia_Atual_Acrescida_Dos_Dias_Do_Acréscimo()
        {
            var tituloBD = TituloParcelamentoValido();
            var boletoAtual = tituloBD.ObterBoletoPorId(BoletoID);
            var dataVencimentoEsperada = Today.AddDays(boletoAtual.Guias.OrderBy(x => x.Exercicio).LastOrDefault(x => x.EhGuiaPrincipal)?.CriterioCobranca?.QuantidadeDiasAVencer ?? 1);
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            RepositorioFeriado.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(dataVencimentoEsperada, titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().BoletoSubstituto.DataVencimento);
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_Do_Boleto_Em_Que_O_Vencimento_Da_Guia_Seja_Futuro_A_Data_De_Vencimento_Do_Novo_Boleto_Deve_Ser_A_Data_DeVencimento_Da_Guia()
        {
            var tituloBD = TituloParcelamentoValido();
            var boletoAtual = tituloBD.ObterBoletoPorId(BoletoID);
            var dataVencimentoEsperada = Today.AddDays(10);

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);
            RepositorioFeriado.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(dataVencimentoEsperada, titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().BoletoSubstituto.DataVencimento);
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_Do_Boleto_O_Novo_Boleto_Deve_Possuir_Uma_Guia_De_Acrescimo_De_Juros_Mora_2ª_Via()
        {
            var tituloBD = TituloParcelamentoValido();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().BoletoSubstituto.Guias.Any(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros_Mora_2ª_Via));
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_Do_Boleto_O_Novo_Boleto_Deve_Possuir_Uma_Guia_De_Acrescimo_De_Recálculo_INPC()
        {
            var tituloBD = TituloParcelamentoValido();
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().BoletoSubstituto.Guias.Any(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Recalculo_INPC));
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_Do_Boleto_Do_Exercício_Anterior_O_Novo_Boleto_Deve_Possuir_Uma_Guia_De_Acrescimo_De_Multa_Moratória_2ª_Via()
        {
            var tituloBD = TituloParcelamentoValido(Today.AddYears(-1).Year);            
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().BoletoSubstituto.Guias.Any(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa_Moratória_2ª_Via));
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_Do_Boleto_Do_Exercício_Anterior_Cujo_Criterio_E_Do_Exercicio_Anterior_E_O_Vencimento_Da_Guia_E_Do_Exercicio_Atual_O_Novo_Boleto_Deve_Possuir_Uma_Guia_De_Acrescimo_De_Multa_Moratória_2ª_Via()
        {
            var tituloBD = TituloParcelamentoValido(Today.AddYears(-1).Year);
            tituloBD.GuiasAtivas.ToList().ForEach(g => g.DataVencimento = Today.AddMonths(-1));
            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().BoletoSubstituto.Guias.Any(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa_Moratória_2ª_Via));
        }


        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_E_A_Mesma_Nao_Possuir_Boleto_Deve_Gerar()
        {
            var tituloBD = TituloParcelamentoValido();

            tituloBD.GuiasAtivas.ToList().ForEach(b=>b.Boleto = null);

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_De_Anuidade_PF_A_Parcela_Deve_Possuir_Vinculo_Das_Guias_E_Boleto_Que_Foi_Gerado()
        {
            var tituloBD = TituloParcelamentoValido();

            tituloBD.GuiasAtivas.ToList().ForEach(b => b.Boleto = null);

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesProfissionalAtivas.Any(x=>x.ParcelasValidas.Any(g=>g.GuiasAtivas.Any(_=>_.NumeroParcela == parcela))));
            Assert.True(titulo.AnuidadesProfissionalAtivas.Any(x => x.ParcelasValidas.Any(g => g.NumeroParcela == parcela && g.Boleto != null)));
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Por_Parcela_De_Anuidade_PJ_A_Parcela_Deve_Possuir_Vinculo_Das_Guias_E_Boleto_Que_Foi_Gerado()
        {
            var tituloBD = TituloParcelamentoPJValido();

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = parcelarAnuidadeService.Gerar2ViaPorParcela(TituloID, parcela, UsuarioLogado);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesEmpresaAtivas.Any(x => x.ParcelasAtivas.Any(g => g.GuiasAtivas.Any(_ => _.NumeroParcela == parcela))));
            Assert.True(titulo.AnuidadesEmpresaAtivas.Any(x => x.ParcelasAtivas.Any(g => g.NumeroParcela == parcela && g.Boleto != null)));
        }

        private Titulo TituloParcelamentoValido(int? exercicio = null)
        {
            exercicio = exercicio ?? Today.Year;

            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();

            var enderecoCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(1)
                .ComPessoaID(1)
                .ComBairro("Bairro")
                .ComCaixaPostal("123456")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComNumero("123456")
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(1456)
                .ComNome("Nome")
                .ComCpfCnpj("02530351120")
                .AdicionarEndereco(enderecoCorrespondencia)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .ComDescricao("Tipo Critério Cobrança")
                .ComTipoPessoa(ETipoPessoa.FÍSICA)
                .PodendoGerarSegundaViaBoleto()
                .Criar();

            var parcela1 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();

            var parcela2 = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();

            var anuidade = AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
                .ComAno(exercicio.Value)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .Criar();

            parcela1.AnuidadeProfissional = anuidade;
            parcela2.AnuidadeProfissional = anuidade;

            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(TituloID)
                .ComValor(600)
                .ComTotalDeParcelas(2)
                .ComSaldo(600)
                .ComPessoa(pessoa)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            anuidade.Titulo = titulo;
            titulo.AnuidadesProfissional.Add(anuidade);
            var natureza = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(15)
                .ComCreditoPlanoContasContabilID(45)
                .ComDebitoPlanoContasContabilID(45)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var criterioAcrescimo = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(58)
                .ComQuantidadeDiasAVencer(10)
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComAnoReferencia(Today.Year)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            var acrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via)
                .ComCriterio(criterioAcrescimo)
                .ComDataInicio(new DateTime(exercicio.Value, 1, 1))
                .ComDataFim(new DateTime(exercicio.Value, 12, 31))
                .ComPorcentagem(1)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            var acrescimoInpc = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComDataInicio(new DateTime(exercicio.Value, 1, 1))
                .ComDataFim(new DateTime(exercicio.Value, 12, 31))
                .ComCriterio(criterioAcrescimo)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            var acrescimoMulta = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via)
                .ComCriterio(criterioAcrescimo)
                .ComNaturezaFinanceira(natureza)
                .ComPorcentagem(20)
                .ComDataInicio(new DateTime(exercicio.Value, 3, 31))
                .ComDataFim(new DateTime(exercicio.Value, 12, 31))
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(exercicio.Value)
                .ComQuantidadeDiasAVencer(10)
                .ComQuantidadeMaximaParcelamento(6)
                .AdicionarAcrescimoDecrescimo(acrescimoInpc)
                .AdicionarAcrescimoDecrescimo(acrescimoJuros)
                .AdicionarAcrescimoDecrescimo(acrescimoMulta)
                .ComNaturezaFinanceira(natureza)
                .ComValor(600)
                .Criar();
            acrescimoJuros.CriterioCobranca = criterioCobranca;
            acrescimoJuros.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            acrescimoInpc.CriterioCobranca = criterioCobranca;
            acrescimoInpc.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            acrescimoMulta.CriterioCobranca = criterioCobranca;
            acrescimoMulta.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            var pagadorPessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComNome("Pessoa")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComCpfCnpj("99999999999")
                .ComPessoaID(1)
                .AdicionarEndereco(enderecoCorrespondencia)
                .Criar();



            var data = Today.Month == EMes.FEVEREIRO.ToInt16() && Today.Day == 29 && !DateTime.IsLeapYear(exercicio.Value) ?
           new DateTime(exercicio.Value, Today.Month, 28) : new DateTime(exercicio.Value, Today.Month, Today.Day);

            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(1)
                .ComDataVencimento(data.AddDays(-10))
                .ComBeneficiarioContaBancaria(ContaBancariaBuilder
                    .CriarUmaNovaContaBancaria()
                    .ComContacaBancariaID(1)
                    .ComBanco(BancoBuilder.CriarUmNovoBanco()
                        .ComBancoID(EBanco.CAIXA_ECONOMICA_FEDERAL.ToInt32())
                        .ComNome(EBanco.CAIXA_ECONOMICA_FEDERAL.Descricao())
                        .Criar()
                    )
                    .ComCarteiraCobranca(ECarteiraCobranca.RG)
                    .ComSituacao(ESituacaoContaBancaria.ATIVA)
                    .AdicionarConvenio(ContaBancariaConvenioBuilder
                        .CriarUmNovoConvenio()
                        .ComSituacao(ESituacaoContaBancaria.ATIVA)
                        .ComContacaGrupoParticionamento(GrupoParticionamentoBuilder
                            .CriarUmNovoGrupoParticionamento()
                            .ComNome("teste")
                            .ComGrupoParticionamentoID(1)
                            .Criar())

                        .Criar())
                    .Criar())
                .ComPagadorPessoa(pagadorPessoa)
                .ComValor(300)
                .Criar();
            var boleto2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(2)
                .ComDataVencimento(data.AddDays(-10))
                .ComPagadorPessoa(pagadorPessoa)
                .ComValor(300)
                .ComBeneficiarioContaBancaria(ContaBancariaBuilder
                    .CriarUmaNovaContaBancaria()
                    .ComContacaBancariaID(1)
                    .ComBanco(BancoBuilder.CriarUmNovoBanco()
                        .ComBancoID(EBanco.CAIXA_ECONOMICA_FEDERAL.ToInt32())
                        .ComNome(EBanco.CAIXA_ECONOMICA_FEDERAL.Descricao())
                        .Criar()
                    )
                    .ComCarteiraCobranca(ECarteiraCobranca.RG)
                    .ComSituacao(ESituacaoContaBancaria.ATIVA)
                    .AdicionarConvenio(ContaBancariaConvenioBuilder
                        .CriarUmNovoConvenio()
                        .ComSituacao(ESituacaoContaBancaria.ATIVA)
                        .ComContacaGrupoParticionamento(GrupoParticionamentoBuilder
                            .CriarUmNovoGrupoParticionamento()
                            .ComNome("teste")
                            .ComGrupoParticionamentoID(1)
                            .Criar())

                        .Criar())
                    .Criar())
                .Criar();
            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(300)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(boleto2.DataVencimento)
                .ComValor(300)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto2)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(2)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .Criar();
            boleto.Guias.Add(guia);
            boleto2.Guias.Add(guia2);
            titulo.Guias.Add(guia);
            titulo.Guias.Add(guia2);
            titulo.DataVencimento = boleto2.DataVencimento;
            return titulo;
        }

        private Titulo TituloParcelamentoPJValido()
        {
            var exercicio = Today.Year;

            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();

            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(1456)
                .ComNome("PJ Nome")
                .ComCpfCnpj("67545648000114")
                .AdicionarEndereco(EnderecoBuilder
                    .CriarUmNovoEndereco()
                    .ComEnderecoID(1)
                    .ComPessoaID(1)
                    .ComBairro("Bairro")
                    .ComCaixaPostal("123456")
                    .ComCep("79072246")
                    .ComLogradouro("Logradouro")
                    .ComNumero("123456")
                    .ComSituacao(ESituacaoEndereco.ATIVO)
                    .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                    .Criar())
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .ComDescricao("Tipo Critério Cobrança")
                .ComTipoPessoa(ETipoPessoa.FÍSICA)
                .PodendoGerarSegundaViaBoleto()
                .Criar();

            var parcela1 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();

            var parcela2 = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();

            var anuidade = AnuidadeEmpresaBuilder.CriarUmaNovaAnuidadeEmpresa()
                .ComAno(exercicio)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .Criar();

            parcela1.AnuidadeEmpresa = anuidade;
            parcela2.AnuidadeEmpresa = anuidade;

            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(TituloID)
                .ComValor(600)
                .ComTotalDeParcelas(2)
                .ComSaldo(600)
                .ComPessoa(pessoa)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            anuidade.Titulo = titulo;
            titulo.AnuidadesEmpresa.Add(anuidade);
            var natureza = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(15)
                .ComCreditoPlanoContasContabilID(45)
                .ComDebitoPlanoContasContabilID(45)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var criterioAcrescimo = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(58)
                .ComQuantidadeDiasAVencer(10)
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComAnoReferencia(Today.Year)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            var acrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via)
                .ComCriterio(criterioAcrescimo)
                .ComDataInicio(new DateTime(exercicio, 1, 1))
                .ComDataFim(new DateTime(exercicio, 12, 31))
                .ComPorcentagem(1)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            var acrescimoInpc = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComDataInicio(new DateTime(exercicio, 1, 1))
                .ComDataFim(new DateTime(exercicio, 12, 31))
                .ComCriterio(criterioAcrescimo)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            var acrescimoMulta = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa_Moratória_2ª_Via)
                .ComCriterio(criterioAcrescimo)
                .ComNaturezaFinanceira(natureza)
                .ComPorcentagem(20)
                .ComDataInicio(new DateTime(exercicio, 3, 31))
                .ComDataFim(new DateTime(exercicio, 12, 31))
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(exercicio)
                .ComQuantidadeDiasAVencer(10)
                .ComQuantidadeMaximaParcelamento(6)
                .AdicionarAcrescimoDecrescimo(acrescimoInpc)
                .AdicionarAcrescimoDecrescimo(acrescimoJuros)
                .AdicionarAcrescimoDecrescimo(acrescimoMulta)
                .ComValor(600)
                .Criar();
            acrescimoJuros.CriterioCobranca = criterioCobranca;
            acrescimoJuros.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            acrescimoInpc.CriterioCobranca = criterioCobranca;
            acrescimoInpc.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            acrescimoMulta.CriterioCobranca = criterioCobranca;
            acrescimoMulta.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
           
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(-60))
                .ComValor(300)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(-30))
                .ComValor(300)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(2)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .Criar();
           
            titulo.Guias.Add(guia);
            titulo.Guias.Add(guia2);
            titulo.DataVencimento = guia2.DataVencimento;
            return titulo;
        }
    }
}