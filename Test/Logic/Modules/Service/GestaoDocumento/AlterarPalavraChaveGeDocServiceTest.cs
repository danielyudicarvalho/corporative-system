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
        public void Dado_Alterar_Palavra_Chave_Em_Que_O_Documento_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var documento = _service.AlterarPalavraChave(Guid.NewGuid(), _usuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Então_A_Palavra_Chave_Deve_Ser_Ativada()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.Palavras.First().SituacaoValorID = ESituacaoGeDocPalavra.PENDENTE;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.All(n => n.SituacaoValorID == ESituacaoGeDocPalavra.ATIVA));
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Marcada_Para_Ser_Cancelada_Então_A_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.Palavras.First().SituacaoValorID = ESituacaoGeDocPalavra.PENDENTE;
            documento.Palavras.First().Cancelada = true;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Ativa_Marcada_Para_Ser_Cancelada_Então_A_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.Palavras.First().Cancelada = true;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_A_Última_Ação_Do_Documento_Deve_Ser_Alteração_Palavra_Chave()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Alteração_Palavra_Chave, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(documento);

            documento = _service.AlterarPalavraChave(documento.Id, _usuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Alteração_Palavra_Chave));
        }

        private GeDoc DocumentoValidoParaAlterarPalavraChave()
        {
            var documento = DocumentoValidoParaAlteracao();
            documento.SituacaoValorID = ESituacaoGeDoc.ATIVO;
            var palavraChave = GeDocPalavraChaveBuilder
                .CriarUmaNovaGeDocPalavraChave()
                .ComGeDocPalavraChaveID(10)
                .ComSituacao(ESituacaoGeDocPalavraChave.ATIVA)
                .ComDescricao("Palavra")
                .Criar();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(palavraChave)
                .ComGeDocPalavraID(10)
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Palavras.Add(palavra);
            return documento;
        }
    }
}