namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using System.Linq;
    using static System.DateTime;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    using Test.Logic.Builders.Financeiro.Boleto;
    using Test.Logic.Builders.RecuperacaoCredito;

    [TestFixture]
    public class RecuperacaoCreditoBaixaAutomaticaTest
    {
        private const int usuarioID = 1;

        [Test]
        public void Ao_Atualizar_Pagamento_Por_RetornoBancario_E_A_Mesma_Não_Possuir_Pagamento_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.Parcelas.First(x => x.Boleto != null).Boleto.Guias.First().Movimentos.Clear();
            recuperacaoCredito.AtualizarPagamentoPorRetornoBancario(usuarioID);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Pagamento_Por_RetornoBancario_A_Situação_Da_Parcela_Deve_Ser_Baixada_Automatica()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.AtualizarPagamentoPorRetornoBancario(usuarioID);

            var parcela = recuperacaoCredito.Parcelas.First(x => x.Boleto != null);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBaixaRecuperacaoCredito.BAIXADO_AUTOMÁTICO, parcela.SituacaoBaixaValorID);
        }

        [Test]
        public void Ao_Atualizar_Pagamento_Por_RetornoBancario_O_Valor_Pago_Deve_Corresponder_Ao_Valor_Do_Do_Arquivo_Retorno()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.AtualizarPagamentoPorRetornoBancario(usuarioID);

            var parcela = recuperacaoCredito.Parcelas.First(x => x.Boleto != null);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(parcela.Boleto.Guias.Sum(x=>x.ValorPagoComArquivoDeRetornoSemDesconto), parcela.ValorPago);
        }

        [Test]
        public void Ao_Atualizar_Pagamento_Por_RetornoBancario_Data_Pagamento_Deve_Corresponder_A_Maior_Data_Do_Do_Arquivo_Retorno()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.AtualizarPagamentoPorRetornoBancario(usuarioID);

            var parcela = recuperacaoCredito.Parcelas.First(x => x.Boleto != null);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(parcela.Boleto.Guias.Max(x => x.DataPagamentoArquivoDeRetorno ?? MinValue), parcela.DataPagamento);
        }

        [Test]
        public void Ao_Atualizar_Pagamento_Por_RetornoBancario_O_Valor_Pago_Deve_Ser_Corresponder_Ao_Valor_Da_Parcela()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.AtualizarPagamentoPorRetornoBancario(usuarioID);

            var parcela = recuperacaoCredito.Parcelas.First(x => x.Boleto != null);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(parcela.Valor, parcela.ValorPago);
        }

        [Test]
        public void Ao_Atualizar_Pagamento_A_Parcela_Não_Tiver_Boleto_Não_Deve_Ser_Baixada()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            recuperacaoCredito.AtualizarPagamentoPorRetornoBancario(usuarioID);

            var parcela = recuperacaoCredito.Parcelas.First(x => x.Boleto == null);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(null, parcela.ValorPago);
            Assert.AreEqual(null, parcela.DataPagamento);
            Assert.AreEqual(null, parcela.SituacaoBaixaValorID);
        }

        [Test]
        public void Ao_Atualizar_Pagamento_A_Parcela_Que_O_Boleto_Estiver_Pendente_Não_Deve_Ser_Baixada()
        {
            var recuperacaoCredito = RecuperacaoCreditoValida();
            var parcela = recuperacaoCredito.Parcelas.First(x => x.Boleto == null);
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(6)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComValor(100)
                .Criar();
            parcela.BoletoID = boleto.BoletoID;
            parcela.Boleto = boleto;

            recuperacaoCredito.AtualizarPagamentoPorRetornoBancario(usuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(null, parcela.ValorPago);
            Assert.AreEqual(null, parcela.DataPagamento);
            Assert.AreEqual(null, parcela.SituacaoBaixaValorID);
        }

        [Test]
        public void Ao_Atualizar_Pagamento_A_Parcela_Ja_Estiver_Baixada_Não_Deve_Ser_Baixada_Novamente()
        {

            var dataPagamento = Today.AddDays(-15);

            var recuperacaoCredito = RecuperacaoCreditoValida();
            var parcela = recuperacaoCredito.Parcelas.First(x => x.Boleto == null);
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(6)
                .BaixadoAutomatico()
                .ComValor(100)
                .Criar();
            parcela.BoletoID = boleto.BoletoID;
            parcela.Boleto = boleto;
            parcela.SituacaoBaixaValorID = ESituacaoBaixaRecuperacaoCredito.BAIXADO_AUTOMÁTICO;
            parcela.DataPagamento = dataPagamento;
            parcela.ValorPago = parcela.Valor;

            recuperacaoCredito.AtualizarPagamentoPorRetornoBancario(usuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(parcela.Valor, parcela.ValorPago);
            Assert.AreEqual(dataPagamento, parcela.DataPagamento);
        }

        private RecuperacaoCredito RecuperacaoCreditoValida()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5)
                .ComValor(100)
                .BaixadoAutomatico()
                .Criar();

            var parcela2 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComDataVencimento(Today.AddDays(30))
                .ComNumeroParcela(2)
                .ComValor(100)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .Criar();

            var parcela1 = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComValor(100)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)

                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTotalParcelas(1)
                .ComValorDevido(1000)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .ComValorTotalJuros(50)
                .ComPorcentagemDescontoJuros(90)
                .ComTotalParcelas(2)
                .ComTituloID(5)
                .Criar();

            parcela1.RecuperacaoCredito = recuperacaoCredito;
            parcela1.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            parcela2.RecuperacaoCredito = recuperacaoCredito;
            parcela2.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;

            return recuperacaoCredito;

        }

    }
}
