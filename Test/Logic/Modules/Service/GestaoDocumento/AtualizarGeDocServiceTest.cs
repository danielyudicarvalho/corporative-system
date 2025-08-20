namespace Test.Logic.Modules.Service.GestaoDocumento
{
    using Builders.Administracao;
    using Builders.Cadastro.Arquivo;
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Autenticacao;
    using static System.DateTime;

    [TestFixture]
    public partial class GeDocServiceTest
    {
        [Test]
        public void Dado_Atualizar_Documento_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Campo_Documento_Substituto_Do_Documento_Dev_Estar_Preenchido()
        {
            var documento = DocumentoValidoParaAtualizacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, documento.DocumentoSubstituto);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_Os_Campos_Alterados_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(documentoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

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
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(documentoTela, _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.DocumentoSubstituto.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.ATIVA));
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_A_Situação_Do_Documento_Substituto_Deve_Ser_Em_Análise()
        {
            var documento = DocumentoValidoParaAtualizacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDoc.EM_ANÁLISE, documento.DocumentoSubstituto.SituacaoValorID);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Campo_Documento_Substituído_Do_Documento_Substituto_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Documento()
        {
            var documento = DocumentoValidoParaAtualizacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, documento.DocumentoSubstituto.DocumentoSubstituido);
            Assert.AreEqual(documento.GeDocID, documento.DocumentoSubstituto.GeDocSubstituidoID);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_A_Última_Ação_Do_Documento_Substituto_Deve_Ser_Atualizar_Documento()
        {
            var documento = DocumentoValidoParaAtualizacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Atualizar_Documento, documento.DocumentoSubstituto.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Campo_PermiteConsultaExterna_Do_Documento_Substituto_Deve_Corresponder_Ao_Campo_PermiteConsultaExterna_Do_Documento_Substituído()
        {
            var documento = DocumentoValidoParaAtualizacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.PermiteConsultaExterna, documento.DocumentoSubstituto.PermiteConsultaExterna);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Campo_ExibirNoAcessoRapido_Do_Documento_Substituto_Deve_Corresponder_Ao_Campo_ExibirNoAcessoRapido_Do_Documento_Substituído()
        {
            var documento = DocumentoValidoParaAtualizacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.ExibirNoAcessoRapido, documento.DocumentoSubstituto.ExibirNoAcessoRapido);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Documento_Substituto_Deve_Possuir_Nível_De_Acesso_Ativo()
        {
            var documento = DocumentoValidoParaAtualizacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.DocumentoSubstituto.NiveisAtivos.Any());
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_Os_Níveis_De_Acesso_Do_Documento_Substituto_Deve_Corresponder_Aos_Níveis_De_Acesso_Do_Documento_Substituído()
        {
            var documento = DocumentoValidoParaAtualizacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documento.PermiteConsultaExterna, documento.DocumentoSubstituto.PermiteConsultaExterna);
        }

        [Test]
        public void Dado_Atualizar_Documento_Realizado_O_Documento_Substituto_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaAtualizacao();
            var documentoTela = AtualizacaoDocumentoTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AreaAlteracao());
            _servicoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ServicoAlteracao());
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            documento = _service.Atualizar(AtualizacaoDocumentoTela(), _nomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Atualizar_Documento, documento.DocumentoSubstituto.Historicos.Last().AcaoValorID);
            Assert.AreEqual(ESituacaoGeDoc.EM_ANÁLISE, documento.DocumentoSubstituto.Historicos.Last().SituacaoValorID);
            Assert.AreEqual(documento.PermiteConsultaExterna, documento.DocumentoSubstituto.PermiteConsultaExterna);
            Assert.AreEqual(documento.ExibirNoAcessoRapido, documento.DocumentoSubstituto.ExibirNoAcessoRapido);
            Assert.AreEqual(documento.DocumentoSubstituto.Historicos.Last().Area.AreaID, documentoTela.AreaID);
            Assert.AreEqual(documento.DocumentoSubstituto.Historicos.Last().Servico.ServicoID, documentoTela.ServicoID);
            Assert.AreEqual(documento.DocumentoSubstituto.Historicos.Last().Descricao, documentoTela.Descricao);
            Assert.AreEqual(documento.DocumentoSubstituto.Historicos.Last().DocumentoOriginal.SumarioAnexoID, documentoTela.SumarioAnexoOriginalID);
            Assert.AreEqual(documento.DocumentoSubstituto.Historicos.Last().DocumentoVisualizacao.SumarioAnexoID, documentoTela.SumarioAnexoVisualizacaoID);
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