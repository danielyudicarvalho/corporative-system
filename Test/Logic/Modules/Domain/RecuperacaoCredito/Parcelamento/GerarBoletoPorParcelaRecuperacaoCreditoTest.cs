namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Por_Parcela_Em_Que_A_Recuperação_De_Crédito_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoPorParcela();
            recuperacaoCredito.SituacaoValorID = ESituacaoRecuperacaoCredito.CANCELADA;

            recuperacaoCredito.VerificaSePodeGerarBoletoPorParcela(recuperacaoCredito.ParcelasAtivas.First().NumeroParcela);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Por_Parcela_Em_Que_A_Recuperação_De_Crédito_Não_Possua_A_Parcela_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoPorParcela();
            recuperacaoCredito.Parcelas.Clear();

            recuperacaoCredito.VerificaSePodeGerarBoletoPorParcela(1);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Por_Parcela_Em_Que_A_Parcela_Informada_Da_Recuperação_De_Crédito_Não_Possua_Guias_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoPorParcela();
            recuperacaoCredito.ParcelasAtivas.ToList().ForEach(parcela => parcela.Guias.Clear());

            recuperacaoCredito.VerificaSePodeGerarBoletoPorParcela(recuperacaoCredito.ParcelasAtivas.First().NumeroParcela);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Por_Parcela_Em_Que_A_Parcela_Informada_Da_Recuperação_De_Crédito_Esteja_Vencida_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoPorParcela();
            recuperacaoCredito.ParcelasAtivas.ToList().ForEach(parcela => parcela.DataVencimento = Today.AddDays(-1));

            recuperacaoCredito.VerificaSePodeGerarBoletoPorParcela(recuperacaoCredito.ParcelasAtivas.First().NumeroParcela);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Por_Parcela_Em_Que_A_Parcela_Informada_Da_Recuperação_De_Crédito_Já_Possua_Boleto_Gerado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoPorParcela();
            recuperacaoCredito.ParcelasAtivas.ToList().ForEach(parcela => parcela.BoletoID = 1);

            recuperacaoCredito.VerificaSePodeGerarBoletoPorParcela(recuperacaoCredito.ParcelasAtivas.First().NumeroParcela);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Por_Parcela_Em_Que_A_Parcela_Informada_Da_Recuperação_De_Crédito_Esteja_Valida_Mas_Que_A_Recuperação_De_Crédito_Possua_Outras_Parcelas_Atrasadas_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoPorParcela();
            recuperacaoCredito.ParcelasAtivas.ToList().ForEach(parc =>
            {
                parc.DataVencimento = Today.AddDays(-1);
                parc.Guias.ToList().ForEach(g => g.BoletoID = 1);
            });
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .Criar();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .AdicionarGuia(guia)
                .Criar();
            parcela.RecuperacaoCredito = recuperacaoCredito;
            parcela.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            recuperacaoCredito.TotalParcelas = 2;
            recuperacaoCredito.Parcelas.Add(parcela);

            recuperacaoCredito.VerificaSePodeGerarBoletoPorParcela(parcela.NumeroParcela);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Boleto_Por_Parcela_Em_Que_A_Parcela_Informada_Da_Recuperação_De_Crédito_Esteja_Valida_Mas_Que_A_Recuperação_De_Crédito_Possua_Parcela_Anterior_Sem_Boleto_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoPorParcela();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .Criar();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComDataVencimento(Today.AddDays(30))
                .ComNumeroParcela(2)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .AdicionarGuia(guia)
                .Criar();
            parcela.RecuperacaoCredito = recuperacaoCredito;
            parcela.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            recuperacaoCredito.TotalParcelas = 2;
            recuperacaoCredito.Parcelas.Add(parcela);

            recuperacaoCredito.VerificaSePodeGerarBoletoPorParcela(parcela.NumeroParcela);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atribuir_Boleto_Por_Parcela_O_Campo_BoletoID_Da_Parcela_Da_Recuperação_De_Crédito_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_BoletoID()
        {
            var recuperacaoCredito = RecuperacaoCreditoValidaParaGerarBoletoPorParcela();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .Criar();

            recuperacaoCredito.AtribuirBoletoBoletoPorParcela(recuperacaoCredito.ParcelasAtivas.First().NumeroParcela, boleto, _usuarioLogado.UsuarioID);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ParcelasAtivas.First().BoletoID.HasValue);
            Assert.AreEqual(boleto.BoletoID, recuperacaoCredito.ParcelasAtivas.First().BoletoID);
        }

        private RecuperacaoCredito RecuperacaoCreditoValidaParaGerarBoletoPorParcela()
        {
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .Criar();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .AdicionarGuia(guia)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTotalParcelas(1)
                .AdicionarParcela(parcela)
                .Criar();

            parcela.RecuperacaoCredito = recuperacaoCredito;
            parcela.RecuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            return recuperacaoCredito;
        }
    }
}