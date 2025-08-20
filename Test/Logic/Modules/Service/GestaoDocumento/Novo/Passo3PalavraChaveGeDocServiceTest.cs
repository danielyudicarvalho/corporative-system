namespace Test.Logic.Modules.Service.GestaoDocumento
{
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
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
        public void Dado_Adicionar_Palavra_Chave_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));
            _palavraChaveRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PalavraChave());

            var documento = _service.AdicionarPalavraChave(Guid.NewGuid(), PalavraChave().GeDocPalavraChaveID, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Palavra_Chave_Realizada_O_Documento_Deve_Possuir_Palavra_Chave_Pendente()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(DocumentoValidoParaAlteracao());
            _palavraChaveRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PalavraChave());

            var documento = _service.AdicionarPalavraChave(Guid.NewGuid(), PalavraChave().GeDocPalavraChaveID, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.PENDENTE));
        }

        [Test]
        public void Dado_Marcar_Palavra_Chave_Para_Ser_Cancelada_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var documento = _service.MarcarPalavraChaveParaSerCancelada(Guid.NewGuid(), PalavraChave().GeDocPalavraChaveID, _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Palavra_Chave_Para_Ser_Cancelada_Realizada_O_Documento_Deve_Possuir_Palavra_Chave_Marcada_Para_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavraAtiva = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Palavras.Add(palavraAtiva);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.MarcarPalavraChaveParaSerCancelada(documento.Id, palavraAtiva.GeDocPalavraChaveID, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.Cancelada));
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var documento = _service.InformarPalavraChave(Guid.NewGuid(), _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Então_A_Palavra_Chave_Deve_Ser_Ativada()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavraPendente = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Palavras.Add(palavraPendente);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.All(n => n.SituacaoValorID == ESituacaoGeDocPalavra.ATIVA));
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Marcada_Para_Ser_Cancelada_Então_A_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavraPendente = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var palavraMarcadaParaSerCancelada = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .EstandoCancelada()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Palavras.Add(palavraPendente);
            documento.Palavras.Add(palavraMarcadaParaSerCancelada);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Ativa_Marcada_Para_Ser_Cancelada_Então_A_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavraAtiva = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var palavraMarcadaParaSerCancelada = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .EstandoCancelada()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Palavras.Add(palavraAtiva);
            documento.Palavras.Add(palavraMarcadaParaSerCancelada);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_A_Última_Ação_Do_Documento_Deve_Ser_Passo_3_Palavra_Chave()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Palavras.Add(palavra);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Passo_3________Palavra_Chave, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_A_Situação_Do_Documento_Deve_Ser_Em_Análise()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Palavras.Add(palavra);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDoc.EM_ANÁLISE, documento.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Palavras.Add(palavra);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.InformarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Passo_3________Palavra_Chave && h.SituacaoValorID == ESituacaoGeDoc.EM_ANÁLISE));
        }

        private GeDocPalavraChave PalavraChave()
        {
            return GeDocPalavraChaveBuilder
                .CriarUmaNovaGeDocPalavraChave()
                .ComGeDocPalavraChaveID(10)
                .ComSituacao(ESituacaoGeDocPalavraChave.ATIVA)
                .ComDescricao("Palavra")
                .Criar();
        }
    }
}