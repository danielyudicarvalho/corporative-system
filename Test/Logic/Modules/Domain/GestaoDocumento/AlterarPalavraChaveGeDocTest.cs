namespace Test.Logic.Modules.Domain.GestaoDocumento
{
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GeDocTest
    {
        [Test]
        public void Dado_Adicionar_Palavra_Chave_Ao_Alterar_Palavra_Chave_Em_Que_O_Documento_Não_Esteja_Pendente_Ou_Em_Análise_Ou_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.SituacaoValorID = ESituacaoGeDoc.CANCELADO;

            documento.AdicionarPalavraChave(PalavraChaveAlteracao(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Palavra_Chave_Ao_Alterar_Palavra_Chave_Em_Que_A_Mesma_Já_Tenha_Sido_Adicionada_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();

            documento.AdicionarPalavraChave(documento.Palavras.First().PalavraChave, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Palavra_Chave_Ao_Alterar_Palavra_Chave_Realizada_O_Documento_Deve_Possuir_Palavra_Chave_Pendente()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();

            documento.AdicionarPalavraChave(PalavraChaveAlteracao(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.PENDENTE));
        }

        [Test]
        public void Dado_Marcar_Palavra_Chave_Para_Ser_Cancelada_Ao_Alterar_Palavra_Chave_Em_Que_O_Documento_Não_Esteja_Pendente_Ou_Em_Análise_Ou_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.SituacaoValorID = ESituacaoGeDoc.CANCELADO;

            documento.MarcarPalavraChaveParaSerCancelada(documento.Palavras.First().GeDocPalavraChaveID, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Palavra_Chave_Para_Ser_Cancelada_Ao_Alterar_Palavra_Chave_Em_Que_O_Documento_Não_Possua_A_Palavra_Chave_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.Palavras.First().SituacaoValorID = ESituacaoGeDocPalavra.CANCELADA;

            documento.MarcarPalavraChaveParaSerCancelada(documento.Palavras.First().GeDocPalavraChaveID, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Palavra_Chave_Para_Ser_Cancelada_Ao_Alterar_Palavra_Chave_Realizada_O_Documento_Deve_Possuir_Palavra_Chave_Marcada_Para_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();

            documento.MarcarPalavraChaveParaSerCancelada(documento.Palavras.First().GeDocPalavraChaveID, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.Cancelada));
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Em_Que_O_Documento_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.SituacaoValorID = ESituacaoGeDoc.CANCELADO;

            documento.AlterarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Então_A_Palavra_Chave_Deve_Ser_Ativado()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.Palavras.First().SituacaoValorID = ESituacaoGeDocPalavra.PENDENTE;

            documento.AlterarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.All(n => n.SituacaoValorID == ESituacaoGeDocPalavra.ATIVA));
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Marcado_Para_Ser_Cancelada_Então_A_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.Palavras.First().SituacaoValorID = ESituacaoGeDocPalavra.PENDENTE;
            documento.Palavras.First().Cancelada = true;

            documento.AlterarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Ativa_Marcado_Para_Ser_Cancelada_Então_A_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();
            documento.Palavras.First().Cancelada = true;

            documento.AlterarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_A_Última_Ação_Do_Documento_Deve_Ser_Alteração_Palavra_Chave()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();

            documento.AlterarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoGeDoc.Alteração_Palavra_Chave, documento.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Alterar_Palavra_Chave_Realizada_O_Documento_Deve_Possuir_Histórico_Valido()
        {
            var documento = DocumentoValidoParaAlterarPalavraChave();

            documento.AlterarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Alteração_Palavra_Chave));
        }

        private GeDocPalavraChave PalavraChaveAlteracao()
        {
            return GeDocPalavraChaveBuilder
                .CriarUmaNovaGeDocPalavraChave()
                .ComGeDocPalavraChaveID(20)
                .ComSituacao(ESituacaoGeDocPalavraChave.ATIVA)
                .ComDescricao("Palavra Palavra")
                .Criar();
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