namespace Test.Logic.Modules.Service.DividaAtiva.Executiva
{
    using Moq;
    using NUnit.Framework;
    using System;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Test.Logic.Builders.DividaAtiva.Executiva.Acompanhamento;

    [TestFixture]
    public partial class AcompanharExecucaoFiscalTest
    {
        [Test]
        public void Ao_Cancelar_Acompanhamento_Da_Execucao_Fiscal_E_A_Mesma_Não_For_Encontrada_Na_Base_De_Dadados_Retornar_Quebra_De_Regra()
        {
            var acompanhamentoTela = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var execucao = service.CancelarAcompanhamento(acompanhamentoTela, usuarioLogado);

            Assert.False(execucao.EhValido, execucao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Acompanhamento_Da_Execucao_Fiscal_E_E_Não_Encontrar_O_Acom_Na_Base_De_Dadados_Retornar_Quebra_De_Regra()
        {
            var acompanhamentoTela = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .Criar();


            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValidaAcompanhamento());

            var execucao = service.CancelarAcompanhamento(acompanhamentoTela, usuarioLogado);

            Assert.False(execucao.EhValido, execucao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Acompanhamento_Da_Execucao_Fiscal_Retornar_Sucesso()
        {
            var acompanhamentoTela = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComDividaAtivaExecucaoFiscalAcompanhamentoID(12)
                .ComJustificativa("Teste")
                .Criar();

            var execucaoBD = ExecucaoValidaAcompanhamento();


            var data = ExecucaoFiscalAcompanhamentoTipoBuilder
                .CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(1)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComTipoMetadadoValorID(ETipoMetadado.Data)
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .Obrigatorio()
                .Criar();

            var item = DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(1)
                .ComData(DateTime.Today)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(DateTime.Now)
                .ComTipo(data)
                .Criar();
            execucaoBD.Acompanhamentos.Add(DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDividaAtivaExecucaoFiscalAcompanhamentoID(12)
                .ComDataCadastro(DateTime.Now)
                .AdicionarItem(item)
                .Criar());


            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(execucaoBD);

            var execucao = service.CancelarAcompanhamento(acompanhamentoTela, usuarioLogado);

            Assert.True(execucao.EhValido, execucao.ObterMensagensPorExtenso());
        }

    }
}
