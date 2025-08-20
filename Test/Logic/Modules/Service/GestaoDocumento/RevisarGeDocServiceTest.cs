namespace Test.Logic.Modules.Service.GestaoDocumento
{
    using Builders.Administracao;
    using Builders.Cadastro.Arquivo;
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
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
        public void Dado_Revisar_Documento_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Os_Campos_Alterados_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(documentoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documentoTela.DataProximaRevisao, documento.DataProximaRevisao);
            Assert.AreEqual(documentoTela.AreaID, documento.AreaID);
            Assert.AreEqual(documentoTela.ServicoID, documento.Servico.ServicoID);
            Assert.AreEqual(documentoTela.Descricao, documento.Descricao);
            Assert.AreEqual(documentoTela.SumarioAnexoOriginalID, documento.DocumentoOriginal.SumarioAnexoID);
            Assert.AreEqual(documentoTela.SumarioAnexoVisualizacaoID, documento.DocumentoVisualizacao.SumarioAnexoID);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Então_A_Palavra_Chave_Deve_Ser_Ativado()
        {
            var documento = DocumentoValidoParaRevisao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documento.Palavras.Add(palavra);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.All(n => n.SituacaoValorID == ESituacaoGeDocPalavra.ATIVA));
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Marcado_Para_Ser_Cancelada_Então_O_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaRevisao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var palavraMarcadaParaSerCancelada = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .EstandoCancelada()
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documento.Palavras.Add(palavra);
            documento.Palavras.Add(palavraMarcadaParaSerCancelada);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Em_Que_O_Documento_Possua_Palavra_Chave_Ativa_Marcado_Para_Ser_Cancelada_Então_O_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaRevisao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var palavraMarcadaParaSerCancelada = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .EstandoCancelada()
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documento.Palavras.Add(palavra);
            documento.Palavras.Add(palavraMarcadaParaSerCancelada);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_A_Situação_Do_Documento_Deve_Ser_Ativo()
        {
            var documento = DocumentoValidoParaRevisao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDoc.ATIVO, documento.SituacaoValorID);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Em_Que_Seja_A_Primeira_Revisão_A_Versão_Do_Documento_Deve_Ser_O_Número_Da_Primeira_Versão_De_Documento()
        {
            var documento = DocumentoValidoParaRevisao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(GeDoc.NumeroPrimeiraVersaoDocumento, documento.Versao);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Em_Que_O_Documento_Possua_Documento_Substituído_A_Versão_Do_Documento_Deve_Ser_O_Versão_Do_Substituído_Mais_Um()
        {
            var documento = DocumentoValidoParaRevisao();
            documento.DocumentoSubstituido = GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComGeDocID(10)
                .ComSituacao(ESituacaoGeDoc.ATIVO)
                .ComVersao(GeDoc.NumeroPrimeiraVersaoDocumento)
                .Criar();
            documento.GeDocSubstituidoID = documento.DocumentoSubstituido.GeDocID;
            var novaVersao = documento.DocumentoSubstituido.Versao + 1;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(novaVersao, documento.Versao);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Em_Que_O_Documento_Possua_Documento_Substituído_A_Situação_Do_Documento_Substituído_Deve_Ser_Substituído()
        {
            var documento = DocumentoValidoParaRevisao();
            documento.DocumentoSubstituido = GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComGeDocID(10)
                .ComSituacao(ESituacaoGeDoc.ATIVO)
                .ComVersao(GeDoc.NumeroPrimeiraVersaoDocumento)
                .Criar();
            documento.GeDocSubstituidoID = documento.DocumentoSubstituido.GeDocID;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDoc.SUBSTITUÍDO, documento.DocumentoSubstituido.SituacaoValorID);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_A_Última_Ação_Do_Documento_Deve_Ser_Revisar_Documento()
        {
            var documento = DocumentoValidoParaRevisao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Revisar_Documento, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(documentoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Revisar_Documento, documento.Historicos.Last().AcaoValorID);
            Assert.AreEqual(ESituacaoGeDoc.ATIVO, documento.Historicos.Last().SituacaoValorID);
            Assert.AreEqual(documento.Historicos.Last().Area.AreaID, documentoTela.AreaID);
            Assert.AreEqual(documento.Historicos.Last().Servico.ServicoID, documentoTela.ServicoID);
            Assert.AreEqual(documento.Historicos.Last().Descricao, documentoTela.Descricao);
            Assert.AreEqual(documento.Historicos.Last().DocumentoOriginal.SumarioAnexoID, documentoTela.SumarioAnexoOriginalID);
            Assert.AreEqual(documento.Historicos.Last().DocumentoVisualizacao.SumarioAnexoID, documentoTela.SumarioAnexoVisualizacaoID);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Os_Campos_De_Atualização_Do_Documento_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var documento = DocumentoValidoParaRevisao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Revisar(RevisaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.DataAtualizacao.HasValue);
            Assert.True(documento.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, documento.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, documento.UsuarioAtualizacaoID);
        }

        private GeDoc DocumentoValidoParaRevisao()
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
                .ComAcao(EAcaoGeDoc.Passo_3________Palavra_Chave)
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
                .ComUltimaAcao(EAcaoGeDoc.Passo_3________Palavra_Chave)
                .ComSituacao(ESituacaoGeDoc.EM_ANÁLISE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .AdicionarHistorico(historico)
                .Criar();
        }
        private GeDoc RevisaoDocumentoTela()
        {
            var sumarioOriginal = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSumarioAnexoID(456987)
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
                .ComSumarioAnexoID(1478963258)
                .ComArquivoID(Guid.NewGuid())
                .Criar();
            var anexoVisualizacao = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[150])
                .ComArquivoID(sumarioVisualizacao.ArquivoID)
                .ComSumarioAnexo(sumarioVisualizacao)
                .Criar();
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComId(Guid.NewGuid())
                .ComDataProximaRevisao(Today.AddDays(10))
                .ComAreaID(AreaAlteracao().AreaID)
                .ComServicoID(ServicoAlteracao().ServicoID)
                .ComDescricao("Descrição Alterada")
                .ComAnexoOriginal(anexoOriginal)
                .ComDocumentoOriginal(sumarioOriginal)
                .ComAnexoVisualizacao(anexoVisualizacao)
                .ComDocumentoVisualizacao(sumarioVisualizacao)
                .Criar();
        }
    }
}