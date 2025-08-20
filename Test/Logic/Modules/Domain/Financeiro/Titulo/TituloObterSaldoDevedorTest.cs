namespace Test.Logic.Modules.Domain.Financeiro.Titulo
{
    using NUnit.Framework;
    using Test.Logic.Builders.Financeiro;
    public  partial class TituloTest
    {
        [Test]
        public void Ao_ObterSaldoDevedor_E_O_Titulo_Possuir_Pagamento_O_Valor_Retornado_Deve_Ser_A_Diferenca_Do_Valor_Menos_Valor_Pago()
        {
            var valorTitulo = 500;
            var valorPago = 100;

            var titulo = TituloBuilder.CriarUmTitulo()
                .ComValor(valorTitulo)
                .ComPagamento(valorPago)
                .Criar();

            Assert.AreEqual(valorTitulo - valorPago, titulo.ObterSaldoDevedor());
        }

        [Test]
        public void Ao_ObterSaldoDevedor_E_O_Titulo_Não_Possuir_Pagamento_O_Valor_Retornado_Deve_O_Valor_Do_Titulo()
        {
            var valorTitulo = 500;

            var titulo = TituloBuilder.CriarUmTitulo()
                .ComValor(valorTitulo)
                .Criar();

            Assert.AreEqual(valorTitulo, titulo.ObterSaldoDevedor());
        }
    }
}
