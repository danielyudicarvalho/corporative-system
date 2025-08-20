namespace Test.Logic.Modules.Domain.DividaAtiva.Executiva
{
    using Test.Logic.Builders.Processo.Administrativo;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_A_Cobrança_Da_Execução_Fiscal_Não_Possua_Controle_De_Pagamento_Valido_Deve_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido = null;

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Controle_De_Pagamento_Valido_Da_Cobrança_Da_Execução_Fiscal_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.SituacaoValorID = ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO;

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Pagamento_Do_Controle_De_Pagamento_Valido_Da_Cobrança_Da_Execução_Fiscal_Não_Esteja_Ativo_Deve_Cancelar()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.SituacaoValorID = ESituacaoDividaAtivaCobrancaPagamento.CANCELADO;

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Pagamento_Do_Controle_De_Pagamento_Valido_Da_Cobrança_Da_Execução_Fiscal_Possua_Baixa_Por_Retorno_Automático_Da_Ação_Judicial_Deve_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComTitulo(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo)
                .ComValor(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.Valor)
                .ComDataPagamento(Now)
                .ComDataCredito(Now)
                .Criar();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.Movimentos.Add(movimento);

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Pagamento_Do_Controle_De_Pagamento_Valido_Da_Cobrança_Da_Execução_Fiscal_Possua_Termo_De_Confissão_Cancelado_Deve_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            var dividaAtivaCartaCobrancaTermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(10)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.CANCELADO)
                .Criar();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao = dividaAtivaCartaCobrancaTermoConfissao;

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Em_Que_O_Pagamento_Do_Controle_De_Pagamento_Valido_Da_Cobrança_Da_Execução_Fiscal_Possua_Termo_De_Confissão_Rescindido_Deve_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            var dividaAtivaCartaCobrancaTermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(10)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.RESCINDIDO)
                .Criar();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao = dividaAtivaCartaCobrancaTermoConfissao;

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_O_Controle_De_Pagamento_Valido_Da_Cobrança_Deve_Ser_Nulo()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(null, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido);
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any());
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_De_Termo_De_Confissão_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Termo_De_Confissão_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            var dividaAtivaCartaCobrancaTermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(10)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(98)
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .Criar())
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA)
                .AdicionarCobrancaPagamento(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento)
                .Criar();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao = dividaAtivaCartaCobrancaTermoConfissao;

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.DividaAtivaTermoConfissao.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Ação_Judicial_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.Titulo.SituacaoValorID == ESituacaoTitulo.CANCELADO));
        }

        [Test]
        public void Dado_Cancelar_Pagamento_Realizado_A_Cobrança_Deve_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.CANCELADO));
        }

        [Test]
        public void Ao_Cancelar_Pagamento_E_Titulo_Financeioro_For_Gerado_Manual_O_Mesmo_Não_Deve_Ser_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.GeradoManual = true;

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO));
        }

        [Test]
        public void Ao_Cancelar_Pagamento_E_Titulo_Financeioro_De_Honorarios_De_Sucumbencia_For_Gerado_Manual_O_Mesmo_Não_Deve_Ser_Cancelado()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaCancelarPagamento();
            execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.GeradoManual = true;

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlesDePagamentosCancelados.Any(c => c.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.ATIVO));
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

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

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

            execucaoFiscal.CancelarPagamento(_usuarioLogado.UsuarioID);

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