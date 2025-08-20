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
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_A_Área_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.Area = null;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_A_Área_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.Area.SituacaoValorID = ESituacaoArea.CANCELADA;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_O_Serviço_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.Servico = null;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_O_Serviço_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.Servico.SituacaoValorID = ESituacao.CANCELADO;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_O_Serviço_Não_Pertença_A_Área_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.Servico.AreaID++;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_A_Descrição_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.Descricao = null;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_O_Anexo_Original_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.AnexoOriginal = null;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_O_Anexo_Para_Visualização_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.AnexoVisualizacao = null;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_A_Última_Ação_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.UltimaAcaoValorID = 0;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_Id_Estiver_Vazio_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();
            geDoc.Id = Guid.Empty;

            geDoc.EstadoValidoDadosDocumento();

            Assert.False(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Documento_Em_Que_O_Documento_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var geDoc = DadosDocumentoValidoParaInsercao();

            geDoc.EstadoValidoDadosDocumento();

            Assert.True(geDoc.EhValido, geDoc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Em_Que_A_Situação_Do_Documento_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            documento.SituacaoValorID = ESituacaoGeDoc.EM_ANÁLISE;

            documento.CopiarDadosDocumentoTela(DocumentoPasso1Tela(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_Os_Campos_Alterados_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaAlteracao();
            var documentoTela = DocumentoPasso1Tela();

            documento.CopiarDadosDocumentoTela(documentoTela, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documentoTela.AreaID, documento.AreaID);
            Assert.AreEqual(documentoTela.ServicoID, documento.Servico.ServicoID);
            Assert.AreEqual(documentoTela.Descricao, documento.Descricao);
            Assert.AreEqual(documentoTela.SumarioAnexoOriginalID, documento.DocumentoOriginal.SumarioAnexoID);
            Assert.AreEqual(documentoTela.SumarioAnexoVisualizacaoID, documento.DocumentoVisualizacao.SumarioAnexoID);
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_A_Situação_Do_Documento_Não_Deve_Sofrer_Alteração()
        {
            var documento = DocumentoValidoParaAlteracao();
            var situacaoOriginal = documento.SituacaoValorID;

            documento.CopiarDadosDocumentoTela(DocumentoPasso1Tela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(situacaoOriginal, documento.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_Em_Que_Nenhuma_Informação_Seja_Alterada_O_Documento_Deve_Possuir_Histórico_Sem_Campos_Preenchidos()
        {
            var documento = DocumentoValidoParaAlteracao();

            documento.CopiarDadosDocumentoTela(DocumentoValidoParaAlteracao(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Passo_1________Dados_Documento && h.Area == null && h.Servico == null && h.Descricao == null && h.DocumentoOriginal == null && h.DocumentoVisualizacao == null));
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_A_Última_Ação_Do_Documento_Deve_Ser_Passo_1_Dados_Documento()
        {
            var documento = DocumentoValidoParaAlteracao();

            documento.CopiarDadosDocumentoTela(DocumentoPasso1Tela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Passo_1________Dados_Documento, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Alterar_Dados_Do_Documento_Realizado_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaAlteracao();
            var documentoTela = DocumentoPasso1Tela();

            documento.CopiarDadosDocumentoTela(DocumentoPasso1Tela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.Historicos.Last().AcaoValorID, EAcaoGeDoc.Passo_1________Dados_Documento);
            Assert.AreEqual(documento.Historicos.Last().Area.AreaID, documentoTela.AreaID);
            Assert.AreEqual(documento.Historicos.Last().Servico.ServicoID, documentoTela.ServicoID);
            Assert.AreEqual(documento.Historicos.Last().Descricao, documentoTela.Descricao);
            Assert.AreEqual(documento.Historicos.Last().DocumentoOriginal.SumarioAnexoID, documentoTela.SumarioAnexoOriginalID);
            Assert.AreEqual(documento.Historicos.Last().DocumentoVisualizacao.SumarioAnexoID, documentoTela.SumarioAnexoVisualizacaoID);
        }

        [Test]
        public void Dado_Alterar_Dados_Documento_Realizado_Os_Campos_De_Atualização_Do_Documento_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var documento = DocumentoValidoParaAlteracao();

            documento.CopiarDadosDocumentoTela(DocumentoPasso1Tela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.DataAtualizacao.HasValue);
            Assert.True(documento.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, documento.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, documento.UsuarioAtualizacaoID);
        }

        private GeDoc DadosDocumentoValidoParaInsercao()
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
            var anexoOriginal = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[150])
                .Criar();
            var anexoVisualizacao = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[150])
                .Criar();
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComArea(area)
                .ComServico(servico)
                .ComDescricao("Descrição")
                .ComAnexoOriginal(anexoOriginal)
                .ComAnexoVisualizacao(anexoVisualizacao)
                .ComId(Guid.NewGuid())
                .ComDataCadastro(Now)
                .ComUltimaAcao(EAcaoGeDoc.Passo_1________Dados_Documento)
                .ComSituacao(ESituacaoGeDoc.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
        private GeDoc DocumentoValidoParaAlteracao()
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
                .ExibidoNoAcessoRapido()
                .PermitindoConsultaExterna()
                .ComId(Guid.NewGuid())
                .ComDataCadastro(Now)
                .ComUltimaAcao(EAcaoGeDoc.Passo_1________Dados_Documento)
                .ComSituacao(ESituacaoGeDoc.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .AdicionarHistorico(historico)
                .Criar();
        }
        private GeDoc DocumentoPasso1Tela()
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