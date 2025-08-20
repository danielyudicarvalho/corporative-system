namespace Test.Logic.Modules.Service.DividaAtiva.Executiva
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        private const string NomeBancoArquivoAtivo = "NomeBanco";

        [Test]
        public void Dada_Execução_Fiscal_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Peticionamento()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());

            var execucaoFiscal = _service.GerarPeticionamento(1, AnexoPeticao(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Execução_Fiscal_Válida_Para_Gerar_Peticionamento_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(execucaoFiscal);
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());
            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoAnexado());

            execucaoFiscal = _service.GerarPeticionamento(1, AnexoPeticao(), NomeBancoArquivoAtivo, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        private DividaAtivaCobrancaExecucaoFiscal DividaAtivaCobrancaExecucaoFiscalValida()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpf(_usuarioLogado.CPF)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .Criar();
            return DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL)
                .Criar();
        }
        private Anexo AnexoPeticao()
        {
            return AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Petição")
                .Criar();
        }
        private ProcessoAdministrativo ProcessoAdministrativoDocumentoAnexado()
        {
            var processoAdministrativo = DividaAtivaCobrancaExecucaoFiscalValida().ProcessoAdministrativo;
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(147852)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();

            processoAdministrativo.Documentos.Add(processoAdmDocumento);
            return processoAdministrativo;
        }
        private Documento Documento()
        {
            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComDocumentoID(15874)
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_Administrativo)
                .ComDescricao("Documento")
                .Criar();
        }
    }
}