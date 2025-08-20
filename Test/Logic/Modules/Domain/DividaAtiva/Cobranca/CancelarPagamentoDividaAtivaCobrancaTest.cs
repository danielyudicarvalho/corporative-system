namespace Test.Logic.Modules.Domain.DividaAtiva.Cobranca
{
    using Test.Logic.Builders.Processo.Administrativo;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaCobrancaTest
    {
        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_A_Cobrança_Não_Possua_Controle_De_Pagamento_Valido_Deve_Retornar_Quebra_De_Regra()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();
            cobranca.ControlePagamentoValido = null;

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Controle_De_Pagamento_Valido_Da_Cobrança_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();
            cobranca.ControlePagamentoValido.SituacaoValorID = ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO;

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Pagamento_Do_Controle_De_Pagamento_Valido_Da_Cobrança_Não_Esteja_Ativo_Deve_Cancelar_O_Controle()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();
            cobranca.ControlePagamentoValido.Pagamento.SituacaoValorID = ESituacaoDividaAtivaCobrancaPagamento.CANCELADO;

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Pagamento_Do_Controle_De_Pagamento_Valido_Da_Cobrança_Possua_Baixa_Por_Retorno_Automático_Da_Ação_Judicial_Deve_Retornar_Quebra_De_Regra()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComTitulo(cobranca.ControlePagamentoValido.Pagamento.Titulo)
                .ComValor(cobranca.ControlePagamentoValido.Pagamento.Titulo.Valor)
                .ComDataPagamento(Now)
                .ComDataCredito(Now)
                .Criar();
            cobranca.ControlePagamentoValido.Pagamento.Titulo.Movimentos.Add(movimento);

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Pagamento_Do_Controle_De_Pagamento_Valido_Da_Cobrança_Possua_Termo_De_Confissão_Cancelado_Deve_Retornar_Quebra_De_Regra()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();
            var dividaAtivaCartaCobrancaTermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(10)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.CANCELADO)
                .Criar();
            cobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao = dividaAtivaCartaCobrancaTermoConfissao;

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Pagamento_Do_Controle_De_Pagamento_Valido_Da_Cobrança_Possua_Termo_De_Confissão_Rescindido_Deve_Retornar_Quebra_De_Regra()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();
            var dividaAtivaCartaCobrancaTermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(10)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO)
                .Criar();
            cobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao = dividaAtivaCartaCobrancaTermoConfissao;

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_O_Controle_De_Pagamento_Valido_Da_Cobrança_Deve_Ser_Nulo()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(null, cobranca.ControlePagamentoValido);
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.True(cobranca.ControlesDePagamentosCancelados.Any());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.True(cobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_De_Termo_De_Confissão_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Termo_De_Confissão_Cancelado()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();
            var dividaAtivaCartaCobrancaTermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(10)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(98)
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .Criar())
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA)
                .AdicionarCobrancaPagamento(cobranca.ControlePagamentoValido.Pagamento)
                .Criar();
            cobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao = dividaAtivaCartaCobrancaTermoConfissao;

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.True(cobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.DividaAtivaTermoConfissao.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Ação_Judicial_Cancelado()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.True(cobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.Titulo.SituacaoValorID == ESituacaoTitulo.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Cancelado()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.True(cobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_Em_Que_O_Título_De_Honorário_De_Sucumbência_Possua_Pagamento_Por_Baixa_Retorno_Automático_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Ativo()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComTitulo(cobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia)
                .ComValor(cobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.Valor)
                .ComDataPagamento(Now)
                .ComDataCredito(Now)
                .Criar();
            cobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.Movimentos.Add(movimento);

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.True(cobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.ATIVO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_Em_Que_O_Título_De_Honorário_De_Sucumbência_Possua_Pagamento_Por_Baixa_Retorno_Online_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Ativo()
        {
            var cobranca = DividaAtivaCobrancaValidaParaCancelarPagamento();
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                .ComTitulo(cobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia)
                .ComValor(cobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.Valor)
                .ComDataPagamento(Now)
                .ComDataCredito(Now)
                .Criar();
            cobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.Movimentos.Add(movimento);

            cobranca.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.True(cobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.ATIVO));
        }

        private DividaAtivaCobranca DividaAtivaCobrancaValidaParaCancelarPagamento()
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
            return cobranca;
        }
    }
}