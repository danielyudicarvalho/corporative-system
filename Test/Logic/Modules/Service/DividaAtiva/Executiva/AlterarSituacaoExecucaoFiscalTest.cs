namespace Test.Logic.Modules.Service.DividaAtiva.Executiva
{
    using System.Linq;
    using Moq;
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        [Test]
        public void Ao_Alterar_Situacao_E_Não_Encontar_Dívida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var execucaoFiscal = _service.AlterarSituacao(0,"Teste", _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situacao_E_A_Situacao_Atual_Não_For_Em_EXECUÇÃO_FISCAL_Ou_EMBARGADO_Retornar_Quebra_De_Regra()
        {

            var execucaoFiscalBD = DividaAtivaCobrancaExecucaoFiscalValida();
            execucaoFiscalBD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(execucaoFiscalBD);

            var execucaoFiscal = _service.AlterarSituacao(0, "Teste", _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situacao_E_Não_Informar_Justificativa_Retornar_Quebra_De_Regra()
        {

            var execucaoFiscalBD = DividaAtivaCobrancaExecucaoFiscalValida();
            execucaoFiscalBD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(execucaoFiscalBD);

            var execucaoFiscal = _service.AlterarSituacao(0, "", _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situação_For_EXECUÇÃO_FISCAL_A_Nova_Deve_Ser_Embargo()
        {

            var execucaoFiscalBD = DividaAtivaCobrancaExecucaoFiscalValida();
            execucaoFiscalBD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(execucaoFiscalBD);

            var execucaoFiscal = _service.AlterarSituacao(0, "Teste", _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaExecutiva.EMBARGADO, execucaoFiscal.SituacaoValorID);
        }

        [Test]
        public void Ao_Alterar_Situação_For_EMBARGADO_A_Nova_Deve_Ser_EXECUÇÃO_FISCAL()
        {

            var execucaoFiscalBD = DividaAtivaCobrancaExecucaoFiscalValida();
            execucaoFiscalBD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.EMBARGADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(execucaoFiscalBD);

            var execucaoFiscal = _service.AlterarSituacao(0, "Teste", _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL, execucaoFiscal.SituacaoValorID);
        }

        [Test]
        public void Ao_Alterar_Situação_Deve_Possuir_Um_Histórico()
        {

            var execucaoFiscalBD = DividaAtivaCobrancaExecucaoFiscalValida();
            execucaoFiscalBD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.EMBARGADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(execucaoFiscalBD);

            var str = "Teste";

            var execucaoFiscal = _service.AlterarSituacao(0, str, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL, execucaoFiscal.Movimentos.Last().SituacaoValorID);
            Assert.AreEqual(str, execucaoFiscal.Movimentos.Last().Justificativa);
        }
    }
}
