namespace Test.Logic.Modules.Domain.DividaAtiva.Cobranca
{
    using Builders.DividaAtiva;
    using Builders.DividaAtiva.Executiva;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using global::Domain.Logic.Entities.Financeiro;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaCobrancaTest
    {
        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Em_Que_A_Situação_Da_Execução_Fiscal_Não_Seja_Execução_Fiscal_Deve_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();
            execucaoFiscal.SituacaoValorID = ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL;

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(TituloAcaoJudicial(), null, _usuarioLogado.UsuarioID);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Em_Que_A_Execução_Fiscal_Não_Possua_Memória_De_Cálculo_Gerada_Deve_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();
            execucaoFiscal.UltimaMemoriaCalculoPagamento = null;

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(TituloAcaoJudicial(), null, _usuarioLogado.UsuarioID);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Em_Que_A_Última_Memória_De_Cálculo_Gerada_Da_Execução_Fiscal_Não_Seja_Do_Dia_Atual_Deve_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();
            execucaoFiscal.UltimaMemoriaCalculoPagamento.DataCadastro = Now.AddDays(-1);

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(TituloAcaoJudicial(), null, _usuarioLogado.UsuarioID);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Realizado_A_Cobrança_Da_Execução_Fiscal_Deve_Possuir_Controle_De_Pagamento_Ativo()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(TituloAcaoJudicial(), null, _usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.SituacaoValorID);
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Realizado_A_Memória_De_Pagamento_Do_Controle_De_Pagamento_Deve_Corresponder_A_Última_Memória_De_Pagamento_Da_Execução_Fiscal()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(TituloAcaoJudicial(), null, _usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(execucaoFiscal.UltimaMemoriaCalculoPagamento, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.MemoriaPagamentoExecucaoFiscal);
            Assert.AreEqual(execucaoFiscal.UltimaMemoriaCalculoPagamentoID, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.DividaAtivaCobrancaExecFiscMemoriaPagID);
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Realizado_O_Controle_De_Pagamento_Da_Cobrança_Da_Execução_Fiscal_Deve_Possuir_Pagamento_Ativo()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(TituloAcaoJudicial(), null, _usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaCobrancaPagamento.ATIVO, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.SituacaoValorID);
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Realizado_O_Pagamento_Do_Controle_De_Pagamento_Da_Cobrança_Da_Execução_Fiscal_Deve_Possuir_Memória_De_Cálculo()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();
            var tituloAcaoJudicial = TituloAcaoJudicial();

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(tituloAcaoJudicial, null, _usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.MemoriasDeCalculos.Any());
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Realizado_O_Pagamento_Do_Controle_De_Pagamento_Da_Cobrança_Da_Execução_Fiscal_Deve_Possuir_Memória_De_Cálculo_Com_A_Memória_De_Cálculo_Final_Da_Última_Memória_De_Pagamento()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();
            var tituloAcaoJudicial = TituloAcaoJudicial();

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(tituloAcaoJudicial, null, _usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.MemoriasDeCalculos.Any(m => m.MemoriaCalculo == execucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal));
            Assert.True(execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.MemoriasDeCalculos.Any(m => m.DividaAtivaMemoriaCalculoID == execucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinalID));
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Realizado_O_Título_Do_Pagamento_Do_Controle_De_Pagamento_Da_Cobrança_Da_Execução_Fiscal_Deve_Corresponder_Ao_Título_Da_Ação_Judicial_Informado()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();
            var tituloAcaoJudicial = TituloAcaoJudicial();

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(tituloAcaoJudicial, null, _usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(tituloAcaoJudicial, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo);
            Assert.AreEqual(tituloAcaoJudicial.TituloID, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloID);
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Realizado_O_Título_De_Honorário_Do_Pagamento_Do_Controle_De_Pagamento_Da_Cobrança_Da_Execução_Fiscal_Deve_Corresponder_Ao_Título_De_Honorário_Informado()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();
            var tituloAcaoJudicial = TituloAcaoJudicial();
            var tituloHonorarioSucumbencia = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(tituloAcaoJudicial.TituloID + 10)
                .Criar();

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(tituloAcaoJudicial, tituloHonorarioSucumbencia, _usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(tituloHonorarioSucumbencia, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia);
            Assert.AreEqual(tituloHonorarioSucumbencia.TituloID, execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbenciaID);
        }

        [Test]
        public void Dado_Adicionar_Controle_De_Pagamento_Da_Execução_Realizado_A_Situação_De_Pagamento_Da_Cobrança_Da_Execução_Fiscal_Deve_Ser_Em_Pagamento()
        {
            var execucaoFiscal = ExecucaoFiscalValidaParaAdicionarControlePagamento();

            execucaoFiscal.AdicionarTituloFinanceiroNaCobranca(TituloAcaoJudicial(), null, _usuarioLogado.UsuarioID);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO, execucaoFiscal.DividaAtivaCobranca.SituacaoPagamentoValorID);
        }

        private DividaAtivaCobrancaExecucaoFiscal ExecucaoFiscalValidaParaAdicionarControlePagamento()
        {
            var memoriaCalculoAcao = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(100)
                .ComValorAtualizado(200)
                .ComCalculo("Cálculo")
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var ultimaMemoriaPagamento = DividaAtivaCobrancaExecFiscMemoriaPagBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .ComDividaAtivaCobrancaExecFiscMemoriaPagID(10)
                .ComMemoriaCalculoAcao(memoriaCalculoAcao)
                .ComMemoriaCalculoFinal(memoriaCalculoAcao)
                .ComDataCadastro(Now)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Execução_Fiscal)
                .ComValor(100)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            return DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL)
                .ComDividaAtivaCobranca(cobranca)
                .AdicionarMemoriaCalculoPagamento(ultimaMemoriaPagamento)
                .ComUltimaMemoriaCalculoPagamento(ultimaMemoriaPagamento)
                .Criar();
        }
        private Titulo TituloAcaoJudicial()
        {
            return TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(10)
                .Criar();
        }
    }
}