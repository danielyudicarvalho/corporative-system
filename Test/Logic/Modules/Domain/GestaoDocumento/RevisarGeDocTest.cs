namespace Test.Logic.Modules.Domain.GestaoDocumento
{
    using Builders.Administracao;
    using Builders.Cadastro.Arquivo;
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeDocTest
    {
        [Test]
        public void Dado_Revisar_Documento_Em_Que_A_Situação_Do_Documento_Não_Seja_Em_Análise_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            documento.SituacaoValorID = ESituacaoGeDoc.ATIVO;

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_A_Área_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.Area = null;

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_A_Área_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.Area.SituacaoValorID = ESituacaoArea.CANCELADA;

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_O_Serviço_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.Servico = null;

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_O_Serviço_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.Servico.SituacaoValorID = ESituacao.CANCELADO;

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_O_Serviço_Não_Pertença_A_Área_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.Servico.AreaID++;

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_A_Descrição_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.Descricao = null;

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_O_Anexo_Original_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.AnexoOriginal = null;

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_O_Anexo_Para_Visualização_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.AnexoVisualizacao = null;

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_A_Data_Da_Próxima_Revisão_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.DataProximaRevisao = null;

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Em_Que_A_Data_Da_Próxima_Revisão_Seja_Retroativa_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();
            documentoTela.DataProximaRevisao = Today.AddDays(-1);

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Os_Campos_Alterados_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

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

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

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

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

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

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_A_Situação_Do_Documento_Deve_Ser_Ativo()
        {
            var documento = DocumentoValidoParaRevisao();

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDoc.ATIVO, documento.SituacaoValorID);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_Em_Que_Seja_A_Primeira_Revisão_A_Versão_Do_Documento_Deve_Ser_O_Número_Da_Primeira_Versão_De_Documento()
        {
            var documento = DocumentoValidoParaRevisao();

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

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

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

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

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDoc.SUBSTITUÍDO, documento.DocumentoSubstituido.SituacaoValorID);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_A_Última_Ação_Do_Documento_Deve_Ser_Revisar_Documento()
        {
            var documento = DocumentoValidoParaRevisao();

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Revisar_Documento, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Revisar_Documento_Realizado_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaRevisao();
            var documentoTela = RevisaoDocumentoTela();

            documento.CopiarDadosRevisarDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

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

            documento.CopiarDadosRevisarDocumentoTela(RevisaoDocumentoTela(), _usuarioLogado.UsuarioID);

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
                .ComAreaID(20)
                .ComDescricao("Área")
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var servico = ServicoBuilder
                .CriarUmNovoServico()
                .ComArea(area)
                .ComServicoID(40)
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
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(40)
                .ComDescricao("Área")
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var servico = ServicoBuilder
                .CriarUmNovoServico()
                .ComArea(area)
                .ComServicoID(60)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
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
                .ComArea(area)
                .ComServico(servico)
                .ComDescricao("Descrição Alterada")
                .ComAnexoOriginal(anexoOriginal)
                .ComDocumentoOriginal(sumarioOriginal)
                .ComAnexoVisualizacao(anexoVisualizacao)
                .ComDocumentoVisualizacao(sumarioVisualizacao)
                .Criar();
        }
    }
}