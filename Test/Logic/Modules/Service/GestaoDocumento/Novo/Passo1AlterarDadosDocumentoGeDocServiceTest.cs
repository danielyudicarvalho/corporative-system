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
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeDocServiceTest
    {
        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var documento = _service.InformarDadosDocumento(DocumentoPasso1Tela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_A_Situação_Do_Documento_Não_Deve_Sofrer_Alteração()
        {
            var documento = DocumentoPasso1ValidoParaAlteracao();
            var situacaoOriginal = documento.SituacaoValorID;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.InformarDadosDocumento(DocumentoPasso1Tela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(situacaoOriginal, documento.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_Em_Que_Nenhuma_Informação_Seja_Alterada_O_Documento_Deve_Possuir_Histórico_Sem_Campos_Preenchidos()
        {
            var documento = DocumentoPasso1ValidoParaAlteracao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(documento.Area);
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(documento.Servico);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.InformarDadosDocumento(documento, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Passo_1________Dados_Documento && h.Area == null && h.Servico == null && h.Descricao == null && h.DocumentoOriginal == null && h.DocumentoVisualizacao == null));
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_A_Última_Ação_Do_Documento_Deve_Ser_Passo_1_Dados_Documento()
        {
            var documento = DocumentoPasso1ValidoParaAlteracao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.InformarDadosDocumento(DocumentoPasso1Tela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Passo_1________Dados_Documento, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoPasso1ValidoParaAlteracao();
            var documentoTela = DocumentoPasso1Tela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.InformarDadosDocumento(documentoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.Historicos.Last().AcaoValorID, EAcaoGeDoc.Passo_1________Dados_Documento);
            Assert.AreEqual(documento.Historicos.Last().Area.AreaID, documentoTela.AreaID);
            Assert.AreEqual(documento.Historicos.Last().Servico.ServicoID, documentoTela.ServicoID);
            Assert.AreEqual(documento.Historicos.Last().Descricao, documentoTela.Descricao);
            Assert.AreEqual(documento.Historicos.Last().DocumentoOriginal.SumarioAnexoID, documentoTela.SumarioAnexoOriginalID);
            Assert.AreEqual(documento.Historicos.Last().DocumentoVisualizacao.SumarioAnexoID, documentoTela.SumarioAnexoVisualizacaoID);
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_Os_Campos_De_Atualização_Do_Documento_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var documento = DocumentoPasso1ValidoParaAlteracao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.InformarDadosDocumento(DocumentoPasso1Tela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.DataAtualizacao.HasValue);
            Assert.True(documento.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, documento.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, documento.UsuarioAtualizacaoID);
        }

        private GeDoc DocumentoPasso1Tela()
        {
            var anexoOriginal = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[150])
                .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 30 })
                .Criar();
            var anexoVisualizacao = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[150])
                .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 50 })
                .Criar();
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComId(Guid.NewGuid())
                .ComAreaID(AreaAlteracao().AreaID)
                .ComServicoID(ServicoAlteracao().ServicoID)
                .ComDescricao("Descrição Alterada")
                .ComAnexoOriginal(anexoOriginal)
                .ComAnexoVisualizacao(anexoVisualizacao)
                .Criar();
        }
        private Area AreaAlteracao()
        {
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(20)
                .ComDescricao("Área")
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
        }
        private Servico ServicoAlteracao()
        {
            return ServicoBuilder
                .CriarUmNovoServico()
                .ComArea(AreaAlteracao())
                .ComServicoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
        }
        private GeDoc DocumentoPasso1ValidoParaAlteracao()
        {
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(10)
                .ComDescricao("Área")
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var servico = ServicoBuilder
                .CriarUmNovoServico()
                .ComArea(area)
                .ComServicoID(10)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var sumarioOriginal = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSumarioAnexoID(147852)
                .ComArquivoID(Guid.NewGuid())
                .Criar();
            var anexoOriginal = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[150])
                .ComArquivoID(sumarioOriginal.ArquivoID)
                .ComSumarioAnexo(sumarioOriginal)
                .Criar();
            var sumarioVisualizacao = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSumarioAnexoID(157)
                .ComArquivoID(Guid.NewGuid())
                .Criar();
            var anexoVisualizacao = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[150])
                .ComArquivoID(sumarioVisualizacao.ArquivoID)
                .ComSumarioAnexo(sumarioVisualizacao)
                .Criar();
            var historico = GeDocHistoricoBuilder
                .CriarUmNovoGeDocHistorico()
                .ComAcao(EAcaoGeDoc.Passo_1________Dados_Documento)
                .Criar();
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComArea(area)
                .ComServico(servico)
                .ComDescricao("Descrição")
                .ComAnexoOriginal(anexoOriginal)
                .ComDocumentoOriginal(sumarioOriginal)
                .ComAnexoVisualizacao(anexoVisualizacao)
                .ComDocumentoVisualizacao(sumarioVisualizacao)
                .ComId(Guid.NewGuid())
                .ComDataCadastro(Now)
                .ComUltimaAcao(EAcaoGeDoc.Passo_2________Nível_Acesso)
                .ComSituacao(ESituacaoGeDoc.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .AdicionarHistorico(historico)
                .Criar();
        }
    }
}