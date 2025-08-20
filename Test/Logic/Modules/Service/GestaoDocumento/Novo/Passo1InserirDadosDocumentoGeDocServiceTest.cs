namespace Test.Logic.Modules.Service.GestaoDocumento
{
    using Builders.Administracao;
    using Builders.Cadastro.Arquivo;
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeDocServiceTest
    {
        private const string _nomeDoBancoArquivoAtivo = "nomeDoBancoArquivoAtivo";

        [Test]
        public void Dado_Inserir_Dados_Documento_Realizado_A_Última_Ação_Do_Documento_Deve_Ser_Passo_1_Dados_Documento()
        {
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Servico());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var documento = _service.InformarDadosDocumento(DadosDocumentoValidoParaInsercao(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Passo_1________Dados_Documento, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Inserir_Dados_Documento_Realizado_Os_Campos_Do_Documento_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var documentoTela = DadosDocumentoValidoParaInsercao();
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Servico());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var documento = _service.InformarDadosDocumento(documentoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documentoTela.AreaID, documento.AreaID);
            Assert.AreEqual(documentoTela.ServicoID, documento.ServicoID);
            Assert.AreEqual(documentoTela.Descricao, documento.Descricao);
        }

        [Test]
        public void Dado_Inserir_Dados_Documento_Realizado_A_Situação_Do_Documento_Deve_Ser_Pendente()
        {
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Servico());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var documento = _service.InformarDadosDocumento(DadosDocumentoValidoParaInsercao(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDoc.PENDENTE, documento.SituacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Dados_Documento_Realizado_O_Documento_Deve_Possuir_Histórico()
        {
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Servico());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var documento = _service.InformarDadosDocumento(DadosDocumentoValidoParaInsercao(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any());
        }

        [Test]
        public void Dado_Inserir_Dados_Documento_Realizado_O_Documento_Deve_Possuir_Histórico_Válido()
        {
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Servico());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var documento = _service.InformarDadosDocumento(DadosDocumentoValidoParaInsercao(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any());
            Assert.True(documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Passo_1________Dados_Documento
                && h.Area.AreaID == documento.AreaID
                && h.Servico.ServicoID == documento.ServicoID
                && h.Descricao == documento.Descricao
                && h.DocumentoOriginal.SumarioAnexoID == documento.SumarioAnexoOriginalID
                && h.DocumentoVisualizacao.SumarioAnexoID == documento.SumarioAnexoVisualizacaoID
                && h.SituacaoValorID == documento.SituacaoValorID));
        }

        [Test]
        public void Dado_Inserir_Dados_Documento_Realizado_Os_Campos_De_Cadastro_Do_Documento_Devem_Estar_Válidos()
        {
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Servico());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var documento = _service.InformarDadosDocumento(DadosDocumentoValidoParaInsercao(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, documento.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, documento.UsuarioCadastroID);
        }

        private GeDoc DadosDocumentoValidoParaInsercao()
        {
            var anexoOriginal = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[150])
                .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 10 })
                .Criar();
            var anexoVisualizacao = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[150])
                .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 20 })
                .Criar();
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComAreaID(10)
                .ComServicoID(10)
                .ComDescricao("Descrição")
                .ComAnexoOriginal(anexoOriginal)
                .ComAnexoVisualizacao(anexoVisualizacao)
                .Criar();
        }
        private Area Area()
        {
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(10)
                .ComDescricao("Área")
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
        }
        private Servico Servico()
        {
            return ServicoBuilder
                .CriarUmNovoServico()
                .ComArea(Area())
                .ComServicoID(10)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
        }
    }
}