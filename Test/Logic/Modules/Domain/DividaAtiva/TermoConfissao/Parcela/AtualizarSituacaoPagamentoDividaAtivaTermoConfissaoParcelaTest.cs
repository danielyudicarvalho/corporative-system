namespace Test.Logic.Modules.Domain.DividaAtiva.TermoConfissao.Parcela
{
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaTermoConfissaoParcelaTest
    {
        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_A_Situação_Da_Baixa_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.SituacaoBaixaValorID = null;

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_A_Situação_Da_Baixa_Seja_Diferente_Da_Situação_Do_Boleto_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_MANUAL;

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_A_Situação_Da_Baixa_Seja_Retorno_Online_E_O_Usuário_Da_Baixa_Manual_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            parcela.UsuarioBaixaManualID = null;
            parcela.DataBaixaManual = Now;
            parcela.DataValidadeBaixaManual = Today.AddDays(DividaAtivaTermoConfissaoParcela.QuantidadeDiasValidadeBaixa);

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_A_Situação_Da_Baixa_Seja_Retorno_Online_E_A_Data_Manual_Da_Baixa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            parcela.UsuarioBaixaManualID = _usuarioLogado.UsuarioID;
            parcela.DataBaixaManual = null;
            parcela.DataValidadeBaixaManual = Today.AddDays(DividaAtivaTermoConfissaoParcela.QuantidadeDiasValidadeBaixa);

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_A_Situação_Da_Baixa_Seja_Retorno_Online_E_A_Data_De_Validade_Da_Baixa_Manual_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            parcela.UsuarioBaixaManualID = _usuarioLogado.UsuarioID;
            parcela.DataBaixaManual = Now;
            parcela.DataValidadeBaixaManual = null;

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_A_Situação_Da_Baixa_Seja_Retorno_Online_E_A_Data_De_Validade_Da_Baixa_Manual_Seja_Maior_Que_O_Limite_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            parcela.UsuarioBaixaManualID = _usuarioLogado.UsuarioID;
            parcela.DataBaixaManual = Now;
            parcela.DataValidadeBaixaManual = Today.AddDays(DividaAtivaTermoConfissaoParcela.QuantidadeDiasValidadeBaixa + 1);

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_O_Valor_Pago_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.ValorPago = null;

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_O_Valor_Pago_Seja_Diferente_Do_Valor_Pago_Do_Boleto_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.ValorPago = parcela.Boleto.ObterValorPago(parcela.Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto()) + 1;

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_A_Data_De_Pagamento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.DataPagamento = null;

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Atualizar_Situação_Pagamento_Em_Que_A_Data_De_Pagamento_Seja_Diferente_Da_Data_De_Pagamento_Do_Boleto_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaComSituacaoPagamentoAtualizada();
            parcela.DataPagamento = (parcela.Boleto.ObterDataPagamento(parcela.Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto()) ?? MinValue).AddDays(1);

            parcela.EstadoValidoAtualizarSituacaoPagamento();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Em_Que_A_Parcela_Não_Possua_Boleto_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValidaParaAtualizarSituacaoPagamento();
            parcela.BoletoID = null;
            parcela.Boleto = null;

            parcela.AtualizarSituacaoPagamento(_usuarioLogado.UsuarioID);

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Em_Que_A_Situação_Do_Boleto_Não_Seja_Baixado_Automático_Ou_Baixado_Por_Retorno_Online_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValidaParaAtualizarSituacaoPagamento();
            parcela.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_MANUAL;

            parcela.AtualizarSituacaoPagamento(_usuarioLogado.UsuarioID);

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Em_Que_A_Parcela_Já_Tenha_Sido_Baixada_Automática_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValidaParaAtualizarSituacaoPagamento();
            parcela.SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;

            parcela.AtualizarSituacaoPagamento(_usuarioLogado.UsuarioID);

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Realizada_Em_Que_O_Boleto_Seja_Baixado_Por_Retorno_Online_A_Parcela_Deve_Estar_Baixada_Por_Retorno_Online()
        {
            var parcela = ParcelaValidaParaAtualizarSituacaoPagamento();
            parcela.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            parcela.Boleto.Guias.ToList().ForEach(guia => guia.Movimentos.ToList().ForEach(movimento => movimento.SituacaoValorID = ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE));

            parcela.AtualizarSituacaoPagamento(_usuarioLogado.UsuarioID);

            Assert.True(parcela.EhValido, parcela.ObterMensagensPorExtenso());
            Assert.True(parcela.SituacaoBaixaValorID.HasValue);
            Assert.True(parcela.DataPagamento.HasValue);
            Assert.True(parcela.ValorPago.HasValue);
            Assert.AreEqual(ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE, parcela.SituacaoBaixaValorID);
            Assert.AreEqual(parcela.Boleto.ObterDataPagamento(parcela.Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto()), parcela.DataPagamento);
            Assert.AreEqual(parcela.Boleto.ObterValorPago(parcela.Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto()), parcela.ValorPago);
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Realizada_Em_Que_O_Boleto_Seja_Baixado_Por_Retorno_Online_A_Parcela_Deve_Possuir_Baixa_Manual()
        {
            var parcela = ParcelaValidaParaAtualizarSituacaoPagamento();
            parcela.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            parcela.Boleto.Guias.ToList().ForEach(guia => guia.Movimentos.ToList().ForEach(movimento => movimento.SituacaoValorID = ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE));
            var dataValidadeBaixaManual = Today.AddDays(DividaAtivaTermoConfissaoParcela.QuantidadeDiasValidadeBaixa);
            parcela.AtualizarSituacaoPagamento(_usuarioLogado.UsuarioID);

            Assert.True(parcela.EhValido, parcela.ObterMensagensPorExtenso());
            Assert.True(parcela.DataBaixaManual.HasValue);
            Assert.True(parcela.DataValidadeBaixaManual.HasValue);
            Assert.True(parcela.UsuarioBaixaManualID.HasValue);
            Assert.AreEqual(Today, parcela.DataBaixaManual.Value.Date);
            Assert.AreEqual(dataValidadeBaixaManual, parcela.DataValidadeBaixaManual);
            Assert.AreEqual(_usuarioLogado.UsuarioID, parcela.UsuarioBaixaManualID);
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Realizada_Em_Que_O_Boleto_Seja_Baixado_Automático_A_Parcela_Deve_Estar_Baixada_Automático()
        {
            var parcela = ParcelaValidaParaAtualizarSituacaoPagamento();

            parcela.AtualizarSituacaoPagamento(_usuarioLogado.UsuarioID);

            Assert.True(parcela.EhValido, parcela.ObterMensagensPorExtenso());
            Assert.True(parcela.SituacaoBaixaValorID.HasValue);
            Assert.True(parcela.DataPagamento.HasValue);
            Assert.True(parcela.ValorPago.HasValue);
            Assert.AreEqual(ESituacaoBoleto.BAIXADO_AUTOMÁTICO, parcela.SituacaoBaixaValorID);
            Assert.AreEqual(parcela.Boleto.ObterDataPagamento(parcela.Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto()), parcela.DataPagamento);
            Assert.AreEqual(parcela.Boleto.ObterValorPago(parcela.Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto()), parcela.ValorPago);
        }

        private DividaAtivaTermoConfissaoParcela ParcelaValidaParaAtualizarSituacaoPagamento()
        {
            var parcela = ParcelaValida();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(-1))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComBoletoID(147852)
                .Criar();
            var tituloMovimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(boleto.Valor)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComDataCredito(Now)
                .ComDataPagamento(Now)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComNumeroDeParcela(parcela.Numero)
                .ComBoleto(boleto)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .AdicionarMovimento(tituloMovimento)
                .Criar();
            boleto.Guias.Add(guia);
            tituloMovimento.Guia = guia;
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(boleto.DataVencimento)
                .ComTituloID(1478525)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .AdicionarMovimento(tituloMovimento)
                .Criar();
            tituloMovimento.Titulo = titulo;
            guia.Titulo = titulo;
            guia.TituloID = titulo.TituloID;
            
            parcela.Boleto = boleto;
            parcela.BoletoID = boleto.BoletoID;
            return parcela;
        }
        private DividaAtivaTermoConfissaoParcela ParcelaComSituacaoPagamentoAtualizada()
        {
            var parcela = ParcelaValidaParaAtualizarSituacaoPagamento();
            parcela.SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
            parcela.ValorPago = parcela.Boleto.ObterValorPago(parcela.Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto());
            parcela.DataPagamento = parcela.Boleto.ObterDataPagamento(parcela.Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto());
            return parcela;
        }
    }
}