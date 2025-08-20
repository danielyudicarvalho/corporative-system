namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao.AtualizarSituacao
{
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoTermoConfissaoDividaAtivaServiceTest
    {
        private const string _nomeBancoArquivoAtivo = "nomeBancoArquivoAtivo";

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_Que_Possua_Parcela_Em_Aberto_Com_Boleto_Baixado_Automático_A_Parcela_Deve_Ser_Baixada_Com_A_Situação_Baixado_Automático()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();
            termoConfissao.ParcelasAtivas.First().Boleto.Guias.ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataCredito(Now)
                    .ComDataPagamento(Now)
                    .ComGuia(guia)
                    .ComTitulo(guia.Titulo)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                guia.Titulo.Movimentos.Add(tituloMovimento);
                guia.Titulo.Saldo -= guia.Valor;
                guia.Movimentos.Add(tituloMovimento);
            });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissao.ParcelasAtivas.First().SituacaoBaixaValorID.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().ValorPago.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().DataPagamento.HasValue);
                Assert.AreEqual(ESituacaoBoleto.BAIXADO_AUTOMÁTICO, termoConfissao.ParcelasAtivas.First().SituacaoBaixaValorID);
                Assert.AreEqual(termoConfissao.ParcelasAtivas.First().Boleto.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO), termoConfissao.ParcelasAtivas.First().ValorPago);
                Assert.AreEqual(termoConfissao.ParcelasAtivas.First().Boleto.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO), termoConfissao.ParcelasAtivas.First().DataPagamento);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_Que_Possua_Parcela_Em_Aberto_Com_Boleto_Baixado_Por_Retorno_Online_A_Parcela_Deve_Ser_Baixada_Com_A_Situação_Baixado_Por_Retorno_Online()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();
            termoConfissao.ParcelasAtivas.First().Boleto.Guias.ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(Now)
                    .ComDataPagamento(Now)
                    .ComGuia(guia)
                    .ComTitulo(guia.Titulo)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
                guia.Titulo.Movimentos.Add(tituloMovimento);
                guia.Titulo.Saldo -= guia.Valor;
                guia.Movimentos.Add(tituloMovimento);
            });
            var dataValidadeBaixaManual = Today.AddDays(DividaAtivaTermoConfissaoParcela.QuantidadeDiasValidadeBaixa);
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissao.ParcelasAtivas.First().DataBaixaManual.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().DataValidadeBaixaManual.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().UsuarioBaixaManualID.HasValue);
                Assert.AreEqual(Today, termoConfissao.ParcelasAtivas.First().DataBaixaManual.Value.Date);
                Assert.AreEqual(dataValidadeBaixaManual, termoConfissao.ParcelasAtivas.First().DataValidadeBaixaManual);
                Assert.AreEqual(_usuarioLogado.UsuarioID, termoConfissao.ParcelasAtivas.First().UsuarioBaixaManualID);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_Que_Possua_Parcela_Em_Aberto_Com_Boleto_Baixado_Por_Retorno_Online_A_Parcela_Deve_Possuir_Baixa_Manual()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();
            termoConfissao.ParcelasAtivas.First().Boleto.Guias.ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(Now)
                    .ComDataPagamento(Now)
                    .ComGuia(guia)
                    .ComTitulo(guia.Titulo)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
                guia.Titulo.Movimentos.Add(tituloMovimento);
                guia.Titulo.Saldo -= guia.Valor;
                guia.Movimentos.Add(tituloMovimento);
            });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissao.ParcelasAtivas.First().SituacaoBaixaValorID.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().ValorPago.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().DataPagamento.HasValue);
                Assert.AreEqual(ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE, termoConfissao.ParcelasAtivas.First().SituacaoBaixaValorID);
                Assert.AreEqual(termoConfissao.ParcelasAtivas.First().Boleto.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE), termoConfissao.ParcelasAtivas.First().ValorPago);
                Assert.AreEqual(termoConfissao.ParcelasAtivas.First().Boleto.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE), termoConfissao.ParcelasAtivas.First().DataPagamento);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_Que_Possua_Parcela_Baixado_Por_Retorno_Online_E_O_Boleto_Tenha_Sido_Baixado_Automático_A_Parcela_Deve_Ser_Baixada_Com_A_Situação_Baixado_Automático()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();
            termoConfissao.ParcelasAtivas.First().SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            termoConfissao.ParcelasAtivas.First().ValorPago = termoConfissao.ParcelasAtivas.First().Valor;
            var dataBaixaManual = Now.AddDays(-1);
            var dataValidadeBaixaManual = Now.AddDays(3);
            termoConfissao.ParcelasAtivas.First().DataPagamento = dataBaixaManual;
            termoConfissao.ParcelasAtivas.First().DataBaixaManual = dataBaixaManual;
            termoConfissao.ParcelasAtivas.First().DataValidadeBaixaManual = dataValidadeBaixaManual;
            termoConfissao.ParcelasAtivas.First().UsuarioBaixaManualID = _usuarioLogado.UsuarioID;
            termoConfissao.ParcelasAtivas.First().Boleto.Guias.ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataCredito(Now)
                    .ComDataPagamento(Now)
                    .ComGuia(guia)
                    .ComTitulo(guia.Titulo)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                guia.Titulo.Movimentos.Add(tituloMovimento);
                guia.Titulo.Saldo -= guia.Valor;
                guia.Movimentos.Add(tituloMovimento);
            });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissao.ParcelasAtivas.First().SituacaoBaixaValorID.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().ValorPago.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().DataPagamento.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().DataBaixaManual.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().DataValidadeBaixaManual.HasValue);
                Assert.True(termoConfissao.ParcelasAtivas.First().UsuarioBaixaManualID.HasValue);
                Assert.AreEqual(ESituacaoBoleto.BAIXADO_AUTOMÁTICO, termoConfissao.ParcelasAtivas.First().SituacaoBaixaValorID);
                Assert.AreEqual(termoConfissao.ParcelasAtivas.First().Boleto.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO), termoConfissao.ParcelasAtivas.First().ValorPago);
                Assert.AreEqual(termoConfissao.ParcelasAtivas.First().Boleto.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO), termoConfissao.ParcelasAtivas.First().DataPagamento);
                Assert.AreEqual(dataBaixaManual, termoConfissao.ParcelasAtivas.First().DataBaixaManual);
                Assert.AreEqual(dataValidadeBaixaManual, termoConfissao.ParcelasAtivas.First().DataValidadeBaixaManual);
                Assert.AreEqual(_usuarioLogado.UsuarioID, termoConfissao.ParcelasAtivas.First().UsuarioBaixaManualID);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_O_Total_De_Parcelas_Pagas_Do_Termo_De_Confissão_Deve_Corresponder_Ao_Total_De_Parcelamentos_Pagos()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();
            termoConfissao.ParcelasAtivas.First().Boleto.Guias.ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(Now)
                    .ComDataPagamento(Now)
                    .ComGuia(guia)
                    .ComTitulo(guia.Titulo)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
                guia.Titulo.Movimentos.Add(tituloMovimento);
                guia.Titulo.Saldo -= guia.Valor;
                guia.Movimentos.Add(tituloMovimento);
            });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.AreEqual(termoConfissaoAtualizado.ParcelasAtivas.Count(p => p.ParcelaEstaPaga), termoConfissaoAtualizado.TotalParcelasPagas);
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_A_Situação_De_Pagamento_Das_Dívidas_Deve_Ser_Parcelado()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();
            termoConfissao.ParcelasAtivas.First().Boleto.Guias.ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(Now)
                    .ComDataPagamento(Now)
                    .ComGuia(guia)
                    .ComTitulo(guia.Titulo)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
                guia.Titulo.Movimentos.Add(tituloMovimento);
                guia.Titulo.Saldo -= guia.Valor;
                guia.Movimentos.Add(tituloMovimento);
            });
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissaoAtualizado.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)));
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_Em_Que_Todas_As_Parcelas_Tenham_Sido_Baixadas_Automática_A_Situação_De_Pagamento_Das_Dívidas_Deve_Ser_Pago()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();
            termoConfissao.ParcelasAtivas.ToList().ForEach(parcela => parcela.Boleto.Guias.ToList().ForEach(guia =>
             {
                 var tituloMovimento = TituloMovimentoBuilder
                     .CriarUmNovoTituloMovimento()
                     .ComValor(guia.Valor)
                     .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                     .ComDataCredito(Now)
                     .ComDataPagamento(Now)
                     .ComGuia(guia)
                     .ComTitulo(guia.Titulo)
                     .Criar();
                 guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                 guia.Titulo.Movimentos.Add(tituloMovimento);
                 guia.Titulo.Saldo -= guia.Valor;
                 guia.Movimentos.Add(tituloMovimento);
             }));
            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao>());

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissaoAtualizado.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PAGO)));
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_Em_Que_Existem_Parcelas_Vencidas_A_Situação_De_Pagamento_Das_Dívidas_Deve_Ser_Inadimplente()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();
            termoConfissao.ParcelasAtivas.First().Boleto.Guias.ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(Now)
                    .ComDataPagamento(Now)
                    .ComGuia(guia)
                    .ComTitulo(guia.Titulo)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
                guia.Titulo.Movimentos.Add(tituloMovimento);
                guia.Titulo.Saldo -= guia.Valor;
                guia.Movimentos.Add(tituloMovimento);
            });

            termoConfissao.ParcelasAtivas.First(p => p.Numero == 2).DataVencimento = Today.AddDays(-1);

            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao } );

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissaoAtualizado.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE)));
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_Em_Que_A_Situacao_Das_Dividas_Esta_Inadimplente_E_Houve_Pagamento_A_Situação_De_Pagamento_Das_Dívidas_Deve_Ser_Parcelado()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();

            foreach (var pagamento in termoConfissao.PagamentosAtivos)
                foreach (var controle in pagamento.ControlesDePagamentosAtivos)
                    controle.Cobranca.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE;

            termoConfissao.ParcelasAtivas.First().Boleto.Guias.ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                    .ComDataCredito(Now)
                    .ComDataPagamento(Now)
                    .ComGuia(guia)
                    .ComTitulo(guia.Titulo)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
                guia.Titulo.Movimentos.Add(tituloMovimento);
                guia.Titulo.Saldo -= guia.Valor;
                guia.Movimentos.Add(tituloMovimento);
            });

            termoConfissao.ParcelasAtivas.First(p => p.Numero == 1).DataPagamento = Today;
            termoConfissao.ParcelasAtivas.First(p => p.Numero == 1).ValorPago = 100;

            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissaoAtualizado.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)));
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_Em_Que_A_Situacao_Das_Dividas_Esta_Inadimplente_E_Nao_Houve_Pagamento_A_Situação_Deve_Continuar_Inadimplente()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();

            termoConfissao.ParcelasAtivas.First(p => p.Numero == 2).DataVencimento = Today.AddDays(-1);

            foreach (var pagamento in termoConfissao.PagamentosAtivos)
                foreach (var controle in pagamento.ControlesDePagamentosAtivos)
                    controle.Cobranca.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE;

            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissaoAtualizado.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE)));
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_De_Parcelamento_Do_Termo_De_Confissão_Realizado_Em_Que_A_Situacao_Das_Dividas_Esta_Parcelado_Com_Parcela_Nao_Vencida_E_Nao_Houve_Pagamento_A_Situação_Deve_Continuar_Parcelado()
        {
            var termoConfissao = DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento();

            termoConfissao.ParcelasAtivas.First(p => p.Numero == 1).DataPagamento  = Today.AddDays(-20);
            termoConfissao.ParcelasAtivas.First(p => p.Numero == 1).ValorPago      = 100;
            termoConfissao.ParcelasAtivas.First(p => p.Numero == 2).DataVencimento = Today.AddDays(10);

            foreach (var pagamento in termoConfissao.PagamentosAtivos)
                foreach (var controle in pagamento.ControlesDePagamentosAtivos)
                    controle.Cobranca.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PARCELADO;

            _repository.Setup(_ => _.ObterTermosComParcelasEmAbertoOuComRetornoOnline()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosAguardandoAssinatura()).Returns(new List<DividaAtivaTermoConfissao>());
            _repository.Setup(_ => _.ObterTermosComParcelasEmAberto()).Returns(new List<DividaAtivaTermoConfissao> { termoConfissao });

            _service.AtualizarSituacao((termoConfissaoAtualizado, total, processados) =>
            {
                Assert.True(termoConfissaoAtualizado.EhValido, termoConfissaoAtualizado.ObterMensagensPorExtenso());
                Assert.True(termoConfissaoAtualizado.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)));
            }, fimAtualizacao => { }, new List<KeyValuePair<int, byte[]>> { new KeyValuePair<int, byte[]>(termoConfissao.ProcessoAdmDocumentoID ?? 0, new byte[50]) }, _nomeBancoArquivoAtivo, _usuarioLogado);
        }

        private DividaAtivaTermoConfissao DividaAtivaTermoConfissaoComParcelasEmAbertoComPagamento()
        {
            var boleto1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(-1))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(147852)
                .Criar();
            var boleto2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(20))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(1596)
                .Criar();
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComBoleto(boleto1)
                .ComNumeroDeParcela(1)
                .ComValor(boleto1.Valor)
                .ComDataVencimento(boleto1.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComBoleto(boleto2)
                .ComNumeroDeParcela(2)
                .ComValor(boleto2.Valor)
                .ComDataVencimento(boleto2.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .Criar();
            boleto1.Guias.Add(guia1);
            boleto2.Guias.Add(guia2);
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(boleto2.DataVencimento)
                .ComTituloID(1478525)
                .ComValor(boleto1.Valor + boleto2.Valor)
                .ComSaldo(boleto1.Valor + boleto2.Valor)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia1)
                .AdicionarGuia(guia2)
                .Criar();
            guia1.Titulo = titulo;
            guia1.TituloID = titulo.TituloID;
            guia2.Titulo = titulo;
            guia2.TituloID = titulo.TituloID;
            var parcela1 = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(1)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComBoleto(boleto1)
                .ComValor(boleto1.Valor)
                .ComDataVencimento(boleto1.DataVencimento)
                .Criar();
            var parcela2 = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(2)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComBoleto(boleto2)
                .ComValor(boleto2.Valor)
                .ComDataVencimento(boleto2.DataVencimento)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)
                .AdicionarDividaAtiva(dividaAtiva)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = cobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = cobranca.DividaAtivaCobrancaID;
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComCobranca(cobranca)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var cobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComTitulo(titulo)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .AdicionarControlePagamento(controlePagamento)
                .Criar();
            return DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .ComValor(parcela1.Valor + parcela2.Valor)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .AdicionarCobrancaPagamento(cobrancaPagamento)
                .Criar();
        }
    }
}