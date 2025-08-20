namespace Test.Logic.Modules.Domain.GestaoDocumento
{
    using Builders.Administracao;
    using Builders.Autenticacao;
    using Builders.Cadastro.Arquivo;
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeDocTest
    {
        [Test]
        public void Dado_Atualizar_Documento_Em_Que_A_Situação_Do_Documento_Não_Seja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            documento.SituacaoValorID = ESituacaoGeDoc.SUBSTITUÍDO;

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Em_Que_O_Documento_Já_Possua_Documento_Substituto_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            documento.DocumentoSubstituto = GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComGeDocID(1547)
                .ComSituacao(ESituacaoGeDoc.EM_ANÁLISE)
                .Criar();
            documento.GeDocSubstitutoID = documento.DocumentoSubstituto.GeDocID;

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Em_Que_A_Área_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            documentoTela.Area = null;

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Em_Que_A_Área_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            documentoTela.Area.SituacaoValorID = ESituacaoArea.CANCELADA;

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Em_Que_O_Serviço_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            documentoTela.Servico = null;

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Em_Que_O_Serviço_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            documentoTela.Servico.SituacaoValorID = ESituacao.CANCELADO;

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Em_Que_O_Serviço_Não_Pertença_A_Área_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            documentoTela.Servico.AreaID++;

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Em_Que_A_Descrição_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            documentoTela.Descricao = null;

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Em_Que_O_Anexo_Original_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            documentoTela.AnexoOriginal = null;

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Em_Que_O_Anexo_Para_Visualização_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            documentoTela.AnexoVisualizacao = null;

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Campo_Documento_Substituto_Do_Documento_Dev_Estar_Preenchido()
        {
            var documento = DocumentoValidoParaAtualizacao();

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, documento.DocumentoSubstituto);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_Os_Campos_Alterados_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documentoTela.AreaID, documento.DocumentoSubstituto.AreaID);
            Assert.AreEqual(documentoTela.ServicoID, documento.DocumentoSubstituto.Servico.ServicoID);
            Assert.AreEqual(documentoTela.Descricao, documento.DocumentoSubstituto.Descricao);
            Assert.AreEqual(documentoTela.SumarioAnexoOriginalID, documento.DocumentoSubstituto.DocumentoOriginal.SumarioAnexoID);
            Assert.AreEqual(documentoTela.SumarioAnexoVisualizacaoID, documento.DocumentoSubstituto.DocumentoVisualizacao.SumarioAnexoID);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_Em_Que_O_Documento_Substituto_Possua_Palavra_Chave_Informada_Então_O_Documento_Substituto_Deve_Possuir_Palavra_Chave_Ativa()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documentoTela.Palavras.Add(palavra);

            documento.AtualizarDocumento(documentoTela, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.DocumentoSubstituto.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.ATIVA));
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_A_Situação_Do_Documento_Substituto_Deve_Ser_Em_Análise()
        {
            var documento = DocumentoValidoParaAtualizacao();

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDoc.EM_ANÁLISE, documento.DocumentoSubstituto.SituacaoValorID);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Campo_Documento_Substituído_Do_Documento_Substituto_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Documento()
        {
            var documento = DocumentoValidoParaAtualizacao();

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, documento.DocumentoSubstituto.DocumentoSubstituido);
            Assert.AreEqual(documento.GeDocID, documento.DocumentoSubstituto.GeDocSubstituidoID);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_A_Última_Ação_Do_Documento_Substituto_Deve_Ser_Atualizar_Documento()
        {
            var documento = DocumentoValidoParaAtualizacao();

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Atualizar_Documento, documento.DocumentoSubstituto.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Campo_PermiteConsultaExterna_Do_Documento_Substituto_Deve_Corresponder_Ao_Campo_PermiteConsultaExterna_Do_Documento_Substituído()
        {
            var documento = DocumentoValidoParaAtualizacao();

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.PermiteConsultaExterna, documento.DocumentoSubstituto.PermiteConsultaExterna);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Campo_ExibirNoAcessoRapido_Do_Documento_Substituto_Deve_Corresponder_Ao_Campo_ExibirNoAcessoRapido_Do_Documento_Substituído()
        {
            var documento = DocumentoValidoParaAtualizacao();

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.ExibirNoAcessoRapido, documento.DocumentoSubstituto.ExibirNoAcessoRapido);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Documento_Substituto_Deve_Possuir_Nível_De_Acesso_Ativo()
        {
            var documento = DocumentoValidoParaAtualizacao();

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.DocumentoSubstituto.NiveisAtivos.Any());
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_Os_Níveis_De_Acesso_Do_Documento_Substituto_Deve_Corresponder_Aos_Níveis_De_Acesso_Do_Documento_Substituído()
        {
            var documento = DocumentoValidoParaAtualizacao();

            documento.AtualizarDocumento(AtualizacaoDocumentoTela(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.PermiteConsultaExterna, documento.DocumentoSubstituto.PermiteConsultaExterna);
        }

        private GeDoc DocumentoValidoParaAtualizacao()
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
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComNome("Perfil")
                .ComPerfilID((int)EPerfil.ADMINISTRADOR)
                .ComGrupoPerfil(EGrupoPerfil.DTI)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            var nivelAcesso = GeDocNivelAcessoBuilder
                .CriarUmNovoGeDocNivelAcesso()
                .ComGeDocNivelAcessoID(10)
                .ComGrupoPerfil(perfil.GrupoPerfilID)
                .ComPerfil(perfil)
                .ComSituacao(ESituacaoGeDocNivelAcesso.ATIVO)
                .Criar();
            return GeDocBuilder
                .CriarUmNovoGeDoc()
                .ComGeDocID(10)
                .ComArea(area)
                .ComServico(servico)
                .ComDescricao("Descrição")
                .ComAnexoOriginal(anexoOriginal)
                .ComDocumentoOriginal(sumarioOriginal)
                .ComAnexoVisualizacao(anexoVisualizacao)
                .ComDocumentoVisualizacao(sumarioVisualizacao)
                .PermitindoConsultaExterna()
                .ExibidoNoAcessoRapido()
                .ComId(Guid.NewGuid())
                .ComDataCadastro(Now)
                .ComUltimaAcao(EAcaoGeDoc.Passo_3________Palavra_Chave)
                .ComSituacao(ESituacaoGeDoc.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .AdicionarHistorico(historico)
                .AdicionarNivelAcesso(nivelAcesso)
                .Criar();
        }
        private GeDoc AtualizacaoDocumentoTela()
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