namespace Test.Logic.Modules.Domain.Financeiro.Boleto
{
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Factories.Financeiro;
    using global::Domain.Logic.Interfaces.Factories.Financeiro;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class BoletoTest : BaseDomainTest
    {
        private readonly IBoletoFactory boletoFactory;

        public BoletoTest()
        {
            boletoFactory = new BoletoFactory();
        }

        [Test]
        public void Boleto_Dado_O_Valor_Igual_A_Somatoria_Das_Guias_Deve_Gerar_Boleto()
        {
            var boleto = boletoFactory.BoletoComValorIgualAoValorDasGuias;

            boleto.ValidarGeracaoBoleto();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Boleto_Dado_O_Valor_Diferente_Da_Somatoria_Das_Guias_Não_Deve_Gerar_Boleto()
        {
            var boleto = boletoFactory.BoletoComValorDiferenteDoValorDasGuias;

            boleto.ValidarGeracaoBoleto();

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Boleto_Dado_Pagador_Com_Endereco_De_Correspondência_Deve_Gerar_Boleto()
        {
            var boleto = boletoFactory.BoletoComPagadorComEnderecoDeCorrespondencia;

            boleto.ValidarGeracaoBoleto();

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Boleto_Dado_Pagador_Sem_Endereco_De_Correspondência_Não_Deve_Gerar_Boleto()
        {
            var boleto = boletoFactory.BoletoComPagadorSemEnderecoDeCorrespondencia;
            boleto.ValidarGeracaoBoleto();

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Boleto_Dado_Valor_Menor_Que_10_Reais_Não_Deve_Gerar_Boleto()
        {
            var boleto = boletoFactory.BoletoComValorInferiorA10Reais;

            boleto.ValidarGeracaoBoleto();

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_Guias_Para_Gerar_2ª_Via_Em_Que_Ao_Menos_Um_Valor_Das_Guias_Originais_Não_Estejam_Presentes_Nas_Novas_Guias_Deve_Retornar_Quebra_De_Regra()
        {
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .ComDescricao(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guiaOriginal = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComNumeroDeParcela(1)
                .ComDataVencimento(Today.AddDays(-100))
                .ComValor(100)
                .ComSituacao(ESituacaoGuia.SUBSTITUIDO)
                .ComCriterioCobranca(criterioCobranca)
                .Criar();
            var guiaOriginalMulta = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(2)
                .ComNumeroDeParcela(1)
                .ComDataVencimento(Today.AddDays(-100))
                .ComValor(50)
                .ComSituacao(ESituacaoGuia.SUBSTITUIDO)
                .ComCriterioCobranca(criterioCobranca)
                .Criar();
            var acrescimoDecrescimoAtualizacaoMonetaria = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária)
                .ComCriterioCobranca(criterioCobranca)
                .Criar();
            var guiaOriginalAtualizacaoMonetaria = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(3)
                .ComNumeroDeParcela(1)
                .ComDataVencimento(Today.AddDays(-100))
                .ComValor(30)
                .ComAcrescimoDecrescimo(acrescimoDecrescimoAtualizacaoMonetaria)
                .ComSituacao(ESituacaoGuia.SUBSTITUIDO)
                .ComCriterioCobranca(criterioCobranca)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(4)
                .ComNumeroDeParcela(1)
                .ComDataVencimento(Today.AddDays(-5))
                .ComValor(100)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComGuiaSubstituida(guiaOriginal)
                .ComCriterioCobranca(criterioCobranca)
                .Criar();
            var guiaMulta = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(5)
                .ComNumeroDeParcela(1)
                .ComDataVencimento(Today.AddDays(-5))
                .ComValor(50)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComGuiaSubstituida(guiaOriginalMulta)
                .ComCriterioCobranca(criterioCobranca)
                .Criar();
            var guiaAtualizacaoMonetaria = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(6)
                .ComNumeroDeParcela(1)
                .ComDataVencimento(Today.AddDays(-5))
                .ComValor(30)
                .ComAcrescimoDecrescimo(acrescimoDecrescimoAtualizacaoMonetaria)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComGuiaSubstituida(guiaOriginalAtualizacaoMonetaria)
                .ComCriterioCobranca(criterioCobranca)
                .Criar();
            var tipoCriterioCobrancaINPC = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.INPC_PF)
                .ComDescricao(ETipoCriterioCobranca.INPC_PF.Descricao())
                .Criar();
            var criterioCobrancaINPC = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(10)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobrancaINPC)
                .Criar();
            var guiaINPC = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(7)
                .ComNumeroDeParcela(1)
                .ComDataVencimento(Today.AddDays(-5))
                .ComValor(50)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComGuiaSubstituida(guiaOriginalMulta)
                .ComCriterioCobranca(criterioCobrancaINPC)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComNossoNumero("369852147")
                .ComBoletoID(1)
                .ComDataVencimento(guia.DataVencimento)
                .ComValor(guia.Valor + guiaMulta.Valor + guiaAtualizacaoMonetaria.Valor)
                .AdicionarGuia(guiaOriginal)
                .AdicionarGuia(guiaOriginalMulta)
                .AdicionarGuia(guiaOriginalAtualizacaoMonetaria)
                .AdicionarGuia(guia)
                .AdicionarGuia(guiaMulta)
                .AdicionarGuia(guiaAtualizacaoMonetaria)
                .AdicionarGuia(guiaINPC)
                .Criar();
            var novasGuias = boleto.CopiarGuiasParaGerar2Via(_usuarioLogado.UsuarioID);
            boleto.Guias.ToList().ForEach(g => g.SituacaoValorID = ESituacaoGuia.SUBSTITUIDO);
            novasGuias.Remove(novasGuias.First());
            var titulo = new Titulo { Guias = boleto.Guias };
            novasGuias.ForEach(novaGuia => titulo.Guias.Add(novaGuia));

            titulo.VerificaSeValoresDasGuiasOriginaisEstaoPresentesNasNovasGuias(1);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }
    }
}