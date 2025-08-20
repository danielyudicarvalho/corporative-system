namespace Test.Logic.Modules.Service.DividaAtiva.Executiva
{
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_E_A_Mesma_Não_For_Encontrada_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(0)
                .ComNumeroProcessoJudicial("123456")
                .ComOrgaoJulgadorID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_E_O_Numero_Informado_Existir_Para_Outro_Processo_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("999999")
                .ComOrgaoJulgadorID(52)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValida());
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(true);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_E_Não_Informar_O_Numero_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComOrgaoJulgadorID(52)
                .ComDataDistribuicao(DateTime.Today)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValida());
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_E_Não_Informar_O_Foro_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("9896")
                .ComOrgaoJulgadorID(0)
                .ComDataDistribuicao(DateTime.Today)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValida());
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_E_Não_Informar_A_Data_Da_Distribuicao_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("9896")
                .ComOrgaoJulgadorID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValida());
            _dividaAtivaRepository
                .Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>()))
                .Returns(false);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_E_Não_Informar_A_Data_Da_Peticao_Inicial_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("9896")
                .ComDataDistribuicao(DateTime.Today)
                .ComOrgaoJulgadorID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValida());
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_E_A_Data_Da_Distribuicao_For_Anterior_A_Data_Da_Emissao_Da_CDA_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("9896")
                .ComOrgaoJulgadorID(15)
                .ComDataPeticao(DateTime.Today)
                .ComDataDistribuicao(DateTime.Today.AddYears(-5))
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValida());
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_E_A_Situação_Da_Execucao_Não_For_EXECUÇÃO_FISCAL_Ou_AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("9896")
                .ComOrgaoJulgadorID(15)
                .ComDataDistribuicao(DateTime.Today)
                .ComDataPeticao(DateTime.Today)
                .Criar();
            var execucaoFiscalDB = ExecucaoValida();
            execucaoFiscalDB.SituacaoValorID = 0;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(execucaoFiscalDB);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("999999")
                .ComOrgaoJulgadorID(52)
                .ComDataDistribuicao(DateTime.Now)
                .ComDataPeticao(DateTime.Today)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValida());
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_A_Mesma_Deve_Possuir_Um_Movimento()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("999999")
                .ComOrgaoJulgadorID(52)
                .ComDataDistribuicao(DateTime.Now)
                .ComDataPeticao(DateTime.Today)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ExecucaoValida());
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.Movimentos.Any(), execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Dados_Da_Execucao_Fiscal_Cuja_A_Situação_For_AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL_A_Mesma_Deve_Ser_Trocada_Para_EXECUÇÃO_FISCAL()
        {
            var execucaoFiscalTela = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("999999")
                .ComOrgaoJulgadorID(52)
                .ComDataDistribuicao(DateTime.Now)
                .ComDataPeticao(DateTime.Today)
                .Criar();
            var execucaoFiscalBD = ExecucaoValida();
            execucaoFiscalBD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(execucaoFiscalBD);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            var execucaoFiscal = _service.InformarDadosExecucaoFiscal(execucaoFiscalTela, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL, execucaoFiscal.SituacaoValorID);
        }

       

        private DividaAtivaCobrancaExecucaoFiscal ExecucaoValida()
        {
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComDataEmissao(DateTime.Today.AddMonths(-20))
                .Criar();

            return DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(15)
                .ComNumeroProcessoJudicial("123456")
                .ComOrgaoJulgadorID(15)
                .ComDataDistribuicao(DateTime.Now)
                .ComDataPeticao(DateTime.Today)
                .ComSituacaoValorID(ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL)
                .AdicionarCertidao(cda)
                .Criar();
        }
    }
}