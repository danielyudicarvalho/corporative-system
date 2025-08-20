namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Salvar_Dados_Passo_2_Realizado_De_Uma_Recuperação_De_Crédito_De_Anuidade_O_Campo_ValorDevido_Deve_Estar_Preenchido_E_Deve_Ser_A_Somatória_Dos_Valores_Das_Anuidades()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();
            var valorDevido = decimal.Round(recuperacaoCredito.AnuidadesAtivas.Sum(d => d.ValorTotalDevido ?? 0), 2);

            recuperacaoCredito.SalvarDadosPasso2(_usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ValorDevido.HasValue);
            Assert.AreNotEqual(0, recuperacaoCredito.ValorDevido);
            Assert.AreEqual(valorDevido, recuperacaoCredito.ValorDevido);
        }

        private RecuperacaoCredito RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2()
        {
            const int valorDevido = 600;
            const int valorMulta = 120;
            const int valorPago = 10;
            var valorTotalDevido = decimal.Round(valorDevido + valorMulta - valorPago, 2);

            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCreditoAnuidadeID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(DateTime.Today)
                .ComAnuidadeProfissionalID(5)
                .ComValorDevido(valorDevido)
                .ComValorMulta(valorMulta)
                .ComValorPago(valorPago)
                .ComValorTotalDevido(valorTotalDevido)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoValidaParaSalvarPasso2();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            recuperacaoCredito.Anuidades.Add(anuidade);
            return recuperacaoCredito;
        }
    }
}
