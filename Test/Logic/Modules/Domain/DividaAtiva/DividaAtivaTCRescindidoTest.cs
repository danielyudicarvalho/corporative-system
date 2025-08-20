namespace Test.Logic.Modules.Domain.DividaAtiva
{
    using System;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using Test.Logic.Builders.DividaAtiva;
    using NUnit.Framework;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;

    [TestFixture]
    public class DividaAtivaTCRescindidoTest
    {
        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Valor_Devido_Retornar_Quebra_De_Regra()
        {
            var termo = TermoRescindidoValido();
            termo.ValorDevido = 0;
            Assert.False(termo.EstadoValido(),termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Valor_Original_Retornar_Quebra_De_Regra()
        {
            var termo = TermoRescindidoValido();
            termo.ValorOriginal = 0;
            Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Data_Termo_Retornar_Quebra_De_Regra()
        {
            var termo = TermoRescindidoValido();
            termo.DataTermoInicial = DateTime.MinValue;

            Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Data_Prescricao_Retornar_Quebra_De_Regra()
        {
            var termo = TermoRescindidoValido();
            termo.DataPrescricao = DateTime.MinValue;

            Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Numero_Termo_Retornar_Quebra_De_Regra()
        {
            var termo = TermoRescindidoValido();
            termo.NumeroTermo = null;

            Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Parcela_Ativa_Retornar_Quebra_De_Regra()
        {
            var termo = TermoRescindidoValido();
            termo.Parcelas.First().SituacaoValorID = ESituacaoDividaAtivaParcelaRescindida.CANCELADA;

            Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Natureza_Do_Termo_Retornar_Quebra_De_Regra()
        {
            var termo = TermoRescindidoValido();
            termo.NaturezaTermoRescindidoValorID = 0;

            Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_TotalParcelasOrigem_Retornar_Quebra_De_Regra()
        {
            var termo = TermoRescindidoValido();
            termo.TotalParcelasOrigem = 0;

            Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Objeto_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var termo = TermoRescindidoValido();
            Assert.True(termo.EstadoValido(), termo.ObterMensagensPorExtenso());

        }

        //[Test]
        //public void Ao_Invocar_O_EstadoValido_E_Possuir_TermoConfissao_Com_PercentualMultaDescumprimento_E_Sem_Calendario_Retornar_Quebra_De_Regra()
        //{
        //    var termo = TermoRescindidoValidoComTermoConfissao();
        //    termo.DividaAtivaTermoConfissao.PercentualMultaDescumprimento = 5;
        //    termo.DividaAtivaTermoConfissao.CalendarioID = null;

        //    Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Ao_Invocar_O_EstadoValido_E_Possuir_TermoConfissao_Com_Calendario_E_Sem_PercentualMultaDescumprimento_Retornar_Quebra_De_Regra()
        //{
        //    var termo = TermoRescindidoValidoComTermoConfissao();
        //    termo.DividaAtivaTermoConfissao.PercentualMultaDescumprimento = null;
        //    termo.DividaAtivaTermoConfissao.CalendarioID = 1;

        //    Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Ao_Invocar_O_EstadoValido_E_Possuir_TermoConfissao_Com_PercentualMultaDescumprimento_Com_Calendario_E_Sem_ValorMulta_Retornar_Quebra_De_Regra()
        //{
        //    var termo = TermoRescindidoValidoComTermoConfissao();
        //    termo.DividaAtivaTermoConfissao.PercentualMultaDescumprimento = 5;
        //    termo.DividaAtivaTermoConfissao.CalendarioID = 1;
        //    termo.ValorMulta = null;

        //    Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Ao_Invocar_O_EstadoValido_E_Possuir_ValorMulta_E_RecuperacaoCredito_Retornar_Quebra_De_Regra()
        //{
        //    var termo = TermoRescindidoValidoComTermoConfissao();
        //    termo.ParcelasAtivas.First(p => p.NumeroParcela == 1).Valor = 100;
        //    termo.ValorMulta  = 5;
        //    termo.ValorDevido = 105;
        //    termo.RecuperacaoCreditoID = 15;

        //    Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Ao_Invocar_O_EstadoValido_E_Possuir_ValorMulta_Sem_O_TermoConfissao_Retornar_Quebra_De_Regra()
        //{
        //    var termo = TermoRescindidoValidoComTermoConfissao();
        //    termo.ParcelasAtivas.First(p => p.NumeroParcela == 1).Valor = 100;
        //    termo.ValorMulta  = 5;
        //    termo.ValorDevido = 105;
        //    termo.DividaAtivaTermoConfissaoID = null;

        //    Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Ao_Invocar_O_EstadoValido_E_Possuir_ValorMulta_Sem_Calendario_Retornar_Quebra_De_Regra()
        //{
        //    var termo = TermoRescindidoValidoComTermoConfissao();
        //    termo.ParcelasAtivas.First(p => p.NumeroParcela == 1).Valor = 100;
        //    termo.ValorMulta  = 5;
        //    termo.ValorDevido = 105;
        //    termo.DividaAtivaTermoConfissao.CalendarioID = null;

        //    Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Ao_Invocar_O_EstadoValido_E_Possuir_ValorMulta_Sem_PercentualMultaDescumprimento_No_TermoConfissao_Retornar_Quebra_De_RegraNovoTeste()
        //{
        //    var termo = TermoRescindidoValidoComTermoConfissao();
        //    termo.ParcelasAtivas.First(p => p.NumeroParcela == 1).Valor = 100;
        //    termo.ValorMulta  = 5;
        //    termo.ValorDevido = 105;
        //    termo.DividaAtivaTermoConfissao.PercentualMultaDescumprimento = null;

        //    Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Ao_Invocar_O_EstadoValido_E_Possuir_ValorMulta_Se_O_Total_Das_Parcelas_Mais_O_ValorMulta_For_Diferente_Do_Valor_Devido_Retornar_Quebra_De_Regra()
        //{
        //    var termo = TermoRescindidoValidoComTermoConfissao();
        //    termo.ParcelasAtivas.First(p => p.NumeroParcela == 1).Valor = 100;
        //    var valorDevido   = termo.ParcelasAtivas.Sum(p => p.Valor);
        //    termo.ValorMulta  = valorDevido * (termo.DividaAtivaTermoConfissao.PercentualMultaDescumprimento / 100);
        //    termo.ValorDevido = (decimal)(valorDevido + termo.ValorMulta);
        //    termo.ValorMulta += 1;

        //    Assert.False(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Ao_Invocar_O_EstadoValido_E_Possuir_ValorMulta_O_ValorDevido_Deve_Ser_O_Valor_Das_Parcelas_Mais_O_ValorMulta()
        //{
        //    var termo = TermoRescindidoValidoComTermoConfissao();

        //    termo.ParcelasAtivas.First(p => p.NumeroParcela == 1).Valor = (decimal)85.3;
        //    var valorDevido = termo.ParcelasAtivas.Sum(p => p.Valor);
        //    termo.ValorMulta = valorDevido * (termo.DividaAtivaTermoConfissao.PercentualMultaDescumprimento / 100);
        //    termo.ValorDevido = (decimal)(valorDevido + termo.ValorMulta);

        //    Assert.AreEqual(termo.ValorDevido, (valorDevido + termo.ValorMulta));
        //    Assert.True(termo.EstadoValido(), termo.ObterMensagensPorExtenso());
        //}

        private DividaAtivaTCRescindido TermoRescindidoValido()
        {
            var parcela = DividaAtivaParcelaRescindidaBuilder.CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComNumeroParcela(1)
                .ComDataCadastro(DateTime.Now)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(5)
                .ComDataVencimento(DateTime.Today.AddDays(-1))
                .Criar();

            return DividaAtivaTCRescindidoBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoBuilder()
                .ComDataPrescricao(DateTime.Today.AddYears(5))
                .ComValorDevido(5)
                .ComDataTermoInicial(DateTime.Today.AddYears(-1))
                .ComDividaAtivaID(5)
                .ComValorOriginal(50)
                .ComNaturezaTermoRescindidoValorID(ENaturezaTermoRescindido.Anuidade)
                .ComNumeroTermo("150")
                .ComTotalParcelasOrigem(2)
                .AdicionarParcela(parcela)
                .Criar();
        }

        private DividaAtivaTCRescindido TermoRescindidoValidoComTermoConfissao()
        {
            var parcela = DividaAtivaParcelaRescindidaBuilder.CriarUmaNovaDividaAtivaTcRescindidoParcela()
                .ComNumeroParcela(1)
                .ComDataCadastro(DateTime.Now)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida.ATIVO)
                .ComValor(5)
                .ComDataVencimento(DateTime.Today.AddDays(-1))
                .Criar();

            var dividaAtivaTermoConfissao = DividaAtivaTermoConfissaoBuilder.CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(10)
                .ComQuantidadeParcela(2)
                .ComTotalParcelasPagas(0)
                .ComNumero("1")
                .ComValor(100)
                .ComCalendarioID(1)
                .ComPercentualMultaDescumprimento(5)
                .Criar();

            return DividaAtivaTCRescindidoBuilder
                .CriarUmaNovaDividaAtivaTcRescindidoBuilder()
                .ComDataPrescricao(DateTime.Today.AddYears(5))
                .ComValorDevido(5)
                .ComDataTermoInicial(DateTime.Today.AddYears(-1))
                .ComDividaAtivaID(5)
                .ComValorOriginal(50)
                .ComNaturezaTermoRescindidoValorID(ENaturezaTermoRescindido.Anuidade)
                .ComNumeroTermo("150")
                .ComTotalParcelasOrigem(2)
                .ComDividaAtivaTermoConfissaoID(10)
                .ComDividaAtivaTermoConfissao(dividaAtivaTermoConfissao)
                .AdicionarParcela(parcela)
                .Criar();
        }


    }
}