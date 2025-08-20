namespace Test.Logic.Modules.Domain.DividaAtiva.Executiva
{
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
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
        public void Ao_Informar_Quitacao_Da_Acao_E_Situação_Na_For_Execução_Fiscal_Retornar_Quebra_De_Regra()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();
            cobranca.SituacaoValorID = ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL;

            cobranca.InformarQuitacaoAcao(Now, 0, 1);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Quitacao_Da_Acao_E_Situação_A_Situação_Do_Processo_Adm_Não_For_Ativo_Retornar_Quebra_De_Regra()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();
            cobranca.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            cobranca.InformarQuitacaoAcao(Now, 0, 1);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Quitacao_Da_Acao_E_Não_Informar_O_Valor_Retornar_Quebra_De_Regra()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();

            cobranca.InformarQuitacaoAcao(Now, 0, 1);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Quitacao_Da_Acao_E_Não_Informar_A_Data_Do_Pagamento_Retornar_Quebra_De_Regra()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();

            cobranca.InformarQuitacaoAcao(MinValue, 10, 1);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Quitacao_Da_Acao_E_A_Data_Do_Pagamento_For_Menor_Que_A_Data_Da_Distribuicao_Retornar_Quebra_De_Regra()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();

            cobranca.InformarQuitacaoAcao(Today.AddMonths(-1), 10, 1);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Quitacao_Da_Acao_E_A_Data_Do_Pagamento_For_Maior_Que_Hoje_Retornar_Quebra_De_Regra()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();

            cobranca.InformarQuitacaoAcao(Today.AddDays(1), 10, 1);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Quitacao_Da_Acao_E_Não_Informar_O_Usuario_Retornar_Quebra_De_Regra()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();

            cobranca.InformarQuitacaoAcao(Today, 10, 0);

            Assert.False(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Quitacao_Da_Acao_E_A_Data_Que_Atenda_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();

            cobranca.InformarQuitacaoAcao(Today, 10, 1);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Quitacao_Da_Acao_E_A_Data_A_Situação_Do_Pagamento_Deve_Ser_PAGO_EM_JUÍZO()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();

            cobranca.InformarQuitacaoAcao(Today, 10, 1);

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_JUÍZO, cobranca.DividaAtivaCobranca.SituacaoPagamentoValorID);
        }

        [Test]
        public void Ao_Informar_Quitacao_Da_Acao_Os_Valores_Informados_Devem_Ser_Igual_Ao_Informado()
        {
            var cobranca = ExecucaoValidaInformarQuitacao();
            cobranca.InformarQuitacaoAcao(Today, 10, 1);

            var movimento = cobranca.Movimentos.Last();

            Assert.True(cobranca.EhValido, cobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_JUÍZO, cobranca.DividaAtivaCobranca.SituacaoPagamentoValorID);
            Assert.AreEqual(Today, cobranca.DataPagamento);
            Assert.AreEqual(10, cobranca.ValorPago);
            Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_JUÍZO, movimento.SituacaoPagamentoValorID);
            Assert.AreEqual(Today, movimento.DataPagamento);
            Assert.AreEqual(10, movimento.ValorPago);
        }

        private DividaAtivaCobrancaExecucaoFiscal ExecucaoValidaInformarQuitacao()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Execução_Fiscal)
                .ComValor(100)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComSituacaoValorID(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL)
                .ComDataDistribuicao(Today.AddDays(-5))
                .ComDividaAtivaCobranca(cobranca)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            cobranca.ExecucaoFiscal = execucaoFiscal;
            return execucaoFiscal;
        }
    }
}