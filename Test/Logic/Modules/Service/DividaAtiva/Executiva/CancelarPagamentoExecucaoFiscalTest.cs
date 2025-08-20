using Test.Logic.Builders.Processo.Administrativo;

namespace Test.Logic.Modules.Service.DividaAtiva.Executiva
{
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_A_Execução_Fiscal_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var execucaoFiscal = _service.CancelarPagamento(1, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_O_Controle_De_Pagamento_Valido_Da_Cobrança_Deve_Ser_Nulo()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(execucaoFiscal);

            execucaoFiscal = _service.CancelarPagamento(execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(null, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido);
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(execucaoFiscal);

            execucaoFiscal = _service.CancelarPagamento(execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(execucaoFiscal);

            execucaoFiscal = _service.CancelarPagamento(execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_De_Termo_De_Confissão_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Termo_De_Confissão_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            var dividaAtivaCartaCobrancaTermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(98)
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .Criar())
                .ComDividaAtivaTermoConfissaoID(10)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA)
                .AdicionarCobrancaPagamento(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento)
                .Criar();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao = dividaAtivaCartaCobrancaTermoConfissao;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(execucaoFiscal);

            execucaoFiscal = _service.CancelarPagamento(execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.DividaAtivaTermoConfissao.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Ação_Judicial_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(execucaoFiscal);

            execucaoFiscal = _service.CancelarPagamento(execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.Titulo.SituacaoValorID == ESituacaoTitulo.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(execucaoFiscal);

            execucaoFiscal = _service.CancelarPagamento(execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_Em_Que_O_Título_De_Honorário_De_Sucumbência_Possua_Pagamento_Por_Baixa_Retorno_Automático_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Ativo()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComTitulo(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia)
                .ComValor(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.Valor)
                .ComDataPagamento(Now)
                .ComDataCredito(Now)
                .Criar();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.Movimentos.Add(movimento);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(execucaoFiscal);

            execucaoFiscal = _service.CancelarPagamento(execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.ATIVO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_Em_Que_O_Título_De_Honorário_De_Sucumbência_Possua_Pagamento_Por_Baixa_Retorno_Online_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Ativo()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                .ComTitulo(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia)
                .ComValor(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.Valor)
                .ComDataPagamento(Now)
                .ComDataCredito(Now)
                .Criar();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.Movimentos.Add(movimento);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(execucaoFiscal);

            execucaoFiscal = _service.CancelarPagamento(execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.ATIVO));
        }

        private DividaAtivaCobrancaExecucaoFiscal DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento()
        {
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(300)
                .Criar();
            var tituloHonorariosSucumbencia = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(2)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(100)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComTitulo(titulo)
                .ComTituloHonorariosSucumbencia(tituloHonorariosSucumbencia)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtivaCobrancaPagamento.ControlesDePagamentos.Add(controlePagamento);
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Execução_Fiscal)
                .ComValor(titulo.Valor)
                .ComControlePagamento(controlePagamento)
                .AdicionarControleDePagamento(controlePagamento)
                .Criar();
            controlePagamento.Cobranca = cobranca;
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL)
                .ComDataDistribuicao(Now.AddDays(-60))
                .ComDividaAtivaCobranca(cobranca)
                .Criar();
            cobranca.ExecucaoFiscal = execucaoFiscal;
            return execucaoFiscal;
        }
    }
}