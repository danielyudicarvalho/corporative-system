namespace Test.Logic.Modules.Domain.DividaAtiva.Executiva
{
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        [Test]
        public void Dado_Informar_Anexo_Da_Petição_Em_Que_O_Anexo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaInformarPeticionamento();

            dividaAtivaCobrancaExecucaoFiscal.InformarAnexoPeticao(null, _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Anexo_Da_Petição_Realizado_O_Campo_ProcessoAdmDocumentoID_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Documento_Da_Petição()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaInformarPeticionamento();
            var documentoPeticao = DocumentoPeticao();

            dividaAtivaCobrancaExecucaoFiscal.InformarAnexoPeticao(documentoPeticao, _usuarioLogado.UsuarioID);

            Assert.True(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaCobrancaExecucaoFiscal.ProcessoAdmDocumentoPeticaoID.HasValue);
            Assert.AreEqual(documentoPeticao.ProcessoAdmDocumentoID, dividaAtivaCobrancaExecucaoFiscal.ProcessoAdmDocumentoPeticaoID);
        }

        [Test]
        public void Dado_Informar_Anexo_Da_Petição_Realizado_A_Execução_Deve_Possuir_Movimento_Com_Ação_Petição_Gerada()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaInformarPeticionamento();
            var documentoPeticao = DocumentoPeticao();

            dividaAtivaCobrancaExecucaoFiscal.InformarAnexoPeticao(documentoPeticao, _usuarioLogado.UsuarioID);

            Assert.True(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaCobrancaExecucaoFiscal.Movimentos.Any(m => m.AcaoValorID == EAcaoDividaAtivaCobrancaExecucaoFiscal.Petição_gerada));
        }

        [Test]
        public void Dado_Informar_Anexo_Da_Petição_Realizado_A_Execução_Deve_Possuir_Movimento_Com_O_Documento_Da_Petição()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaInformarPeticionamento();
            var documentoPeticao = DocumentoPeticao();

            dividaAtivaCobrancaExecucaoFiscal.InformarAnexoPeticao(documentoPeticao, _usuarioLogado.UsuarioID);

            Assert.True(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaCobrancaExecucaoFiscal.Movimentos.Any(m => m.ProcessoAdmDocumentoPeticaoID.HasValue && m.ProcessoAdmDocumentoPeticaoID == documentoPeticao.ProcessoAdmDocumentoID));
        }

        private DividaAtivaCobrancaExecucaoFiscal DividaAtivaCobrancaExecucaoFiscalValidaParaInformarPeticionamento()
        {
            return DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComSituacao(ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL)
                .Criar();
        }
        private ProcessoAdmDocumento DocumentoPeticao()
        {
            return ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(10)
                .Criar();
        }
    }
}