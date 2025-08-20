namespace Test.Logic.Modules.Domain.DividaAtiva.TermoConfissao
{
    using NUnit.Framework;
    using System.Linq;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using Test.Logic.Builders.Financeiro.Anuidade.Empresa;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaTermoConfissaoTest
    {
        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Parcelas_Realizado_O_Total_De_Parcelas_Pagas_Do_Termo_De_Confissão_Deve_Corresponder_Ao_Total_De_Parcelamentos_Pagos()
        {
            var termoConfissao = TermoConfissaoValidoParaAtualizarSituacaoPagamentoParcelas();

            termoConfissao.AtualizarSituacaoPagamentoParcelas(_usuarioLogado.UsuarioID);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(termoConfissao.ParcelasAtivas.Count(p => p.ParcelaEstaPaga), termoConfissao.TotalParcelasPagas);
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Parcelas_Realizado_A_Situação_De_Pagamento_Das_Dívidas_Deve_Ser_Parcelado()
        {
            var termoConfissao = TermoConfissaoValidoParaAtualizarSituacaoPagamentoParcelas();
            termoConfissao.ParcelasAtivas.Last().Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;

            termoConfissao.AtualizarSituacaoPagamentoParcelas(_usuarioLogado.UsuarioID);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)));
        }


        [Test]
        public void Ao_Atualizar_Situação_Pagamento_Parcelas_Da_PrimeiraParcela_E_A_Divida_For_De_Anuidade_De_Empresa_A_Situação_Das_Anuidades_Vinculadas_As_Dívidas_Devem_Ser_Cobran_Em_Divida_Ativa()
        {
            var termoConfissao = TermoConfissaoValidoParaAtualizarSituacaoPagamentoParcelas();
            termoConfissao.ParcelasAtivas.Last().Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;
            termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First()
                .TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;

            termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First().Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeEmpresa(AnuidadeEmpresaBuilder.CriarUmaNovaAnuidadeEmpresa()
                    .ComAno(Today.AddYears(-1).Year)
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .Criar())
                .Criar());

            termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First().Anuidades.First().AnuidadeEmpresa.DividasAtiva.Add(termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First().Anuidades.First());

            termoConfissao.AtualizarSituacaoPagamentoParcelas(_usuarioLogado.UsuarioID);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidade.COBRANÇA_EM_DÍVIDA_ATIVA,termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First().Anuidades.First().AnuidadeEmpresa.SituacaoValorID);
        }

        [Test]
        public void Ao_Atualizar_Situação_Pagamento_Parcelas_Da_PrimeiraParcela_E_A_Divida_For_De_Anuidade_e_Profissional_A_Situação_Das_Anuidades_Vinculadas_As_Dívidas_Devem_Ser_Cobran_Em_Divida_Ativa()
        {
            var termoConfissao = TermoConfissaoValidoParaAtualizarSituacaoPagamentoParcelas();
            termoConfissao.ParcelasAtivas.Last().Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;
            termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First()
                .TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;

            termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First().Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeProfissional(AnuidadeProfissionalBuilder
                    .CriarUmaNovaAnuidadeProfissional()
                    .ComAno(Today.AddYears(-1).Year)
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .Criar())
                .Criar());

            termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First().Anuidades.First().AnuidadeProfissional.DividasAtiva.Add(termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First().Anuidades.First());

            termoConfissao.AtualizarSituacaoPagamentoParcelas(_usuarioLogado.UsuarioID);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidade.COBRANÇA_EM_DÍVIDA_ATIVA, termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.Dividas.First().Anuidades.First().AnuidadeProfissional.SituacaoValorID);
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Parcelas_Realizado_Em_Que_Todas_As_Parcelas_Tenham_Sido_Baixadas_Automática_A_Situação_De_Pagamento_Das_Dívidas_Deve_Ser_Pago()
        {
            var termoConfissao = TermoConfissaoValidoParaAtualizarSituacaoPagamentoParcelas();

            termoConfissao.AtualizarSituacaoPagamentoParcelas(_usuarioLogado.UsuarioID);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PAGO)));
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Parcelas_Realizado_Em_Que_Exista_Parcela_Em_Atraso_A_Situação_De_Pagamento_Das_Dívidas_Deve_Ser_Inadimplente()
        {
            var termoConfissao = TermoConfissaoValidoParaAtualizarSituacaoPagamentoParcelas();
            termoConfissao.ParcelasAtivas.Last().Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;
            termoConfissao.ParcelasAtivas.Last().DataVencimento         = Today.AddDays(-1);

            termoConfissao.AtualizarSituacaoPagamentoParcelas(_usuarioLogado.UsuarioID);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE)));
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Parcelas_Realizado_Em_Que_A_Situação_De_Pagamento_Das_Dívidas_Seja_Inadimplente_E_Pagou_Todas_As_Parcelas_A_Situação_De_Pagamento_Das_Dívidas_Deve_Ser_Pago()
        {
            var termoConfissao = TermoConfissaoValidoParaAtualizarSituacaoPagamentoParcelas();
            termoConfissao.ParcelasAtivas.Last().DataVencimento = Today.AddDays(-1);
            termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE;

            termoConfissao.AtualizarSituacaoPagamentoParcelas(_usuarioLogado.UsuarioID);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PAGO)));
        }

        [Test]
        public void Dado_Atualizar_Situação_Pagamento_Parcelas_Realizado_Em_Que_A_Situação_De_Pagamento_Das_Dívidas_Seja_Inadimplente_E_Ainda_Existem_Parcelas_A_Vencer_A_Situação_De_Pagamento_Das_Dívidas_Deve_Ser_Parcelado()
        {
            var termoConfissao = TermoConfissaoValidoParaAtualizarSituacaoPagamentoParcelas();
            termoConfissao.ParcelasAtivas.Last().Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;
            termoConfissao.ParcelasAtivas.First().DataVencimento = Today.AddDays(-1);
            termoConfissao.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE;

            termoConfissao.AtualizarSituacaoPagamentoParcelas(_usuarioLogado.UsuarioID);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.PagamentosAtivos.All(pag => pag.ControlesDePagamentosAtivos.All(cob => cob.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)));
        }

        private DividaAtivaTermoConfissao TermoConfissaoValidoParaAtualizarSituacaoPagamentoParcelas()
        {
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
                .ComBoleto(boleto)
                .ComValor(boleto.Valor)
                .ComNumeroDeParcela(1)
                .ComDataVencimento(boleto.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .AdicionarMovimento(tituloMovimento)
                .Criar();
            boleto.Guias.Add(guia);
            tituloMovimento.Guia = guia;
            var boleto2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComBoletoID(154566872)
                .Criar();
            var tituloMovimento2 = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(boleto2.Valor)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComDataCredito(Now)
                .ComDataPagamento(Now)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComBoleto(boleto2)
                .ComValor(boleto2.Valor)
                .ComNumeroDeParcela(2)
                .ComDataVencimento(boleto2.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .AdicionarMovimento(tituloMovimento2)
                .Criar();
            boleto2.Guias.Add(guia2);
            tituloMovimento2.Guia = guia2;
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(boleto2.DataVencimento)
                .ComTituloID(1478525)
                .ComValor(boleto.Valor + boleto2.Valor)
                .ComSaldo(boleto.Valor + boleto2.Valor)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .AdicionarGuia(guia2)
                .AdicionarMovimento(tituloMovimento)
                .AdicionarMovimento(tituloMovimento2)
                .Criar();
            tituloMovimento.Titulo = titulo;
            tituloMovimento2.Titulo = titulo;
            guia.Titulo = titulo;
            guia.TituloID = titulo.TituloID;
            guia2.Titulo = titulo;
            guia2.TituloID = titulo.TituloID;
            var parcela = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(1)
                .ComValor(DividaAtivaTermoConfissaoParcela.ValorMinimoDaParcela)
                .ComDataVencimento(Today.AddDays(3))
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComBoleto(boleto)
                .ComDataCadastro(Now)
                .Criar();
            parcela.Boleto = boleto;
            parcela.BoletoID = boleto.BoletoID;
            var parcela2 = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(2)
                .ComValor(DividaAtivaTermoConfissaoParcela.ValorMinimoDaParcela)
                .ComDataVencimento(Today.AddDays(10))
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComBoleto(boleto2)
                .ComDataCadastro(Now)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .AdicionarDividaAtiva(dividaAtiva)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = cobranca;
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
                .AdicionarParcela(parcela)
                .AdicionarParcela(parcela2)
                .AdicionarCobrancaPagamento(cobrancaPagamento)
                .Criar();
        }
    }
}