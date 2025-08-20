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
        public void Dado_Adicionar_Palavra_Chave_Em_Que_O_Documento_Não_Esteja_Pendente_Ou_Em_Análise_Ou_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            documento.SituacaoValorID = ESituacaoGeDoc.CANCELADO;

            documento.AdicionarPalavraChave(PalavraChave(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Palavra_Chave_Em_Que_A_Mesma_Já_Tenha_Sido_Adicionada_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .Criar();
            documento.Palavras.Add(palavra);

            documento.AdicionarPalavraChave(PalavraChave(), _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Palavra_Chave_Realizada_O_Documento_Deve_Possuir_Palavra_Chave_Pendente()
        {
            var documento = DocumentoValidoParaAlteracao();

            documento.AdicionarPalavraChave(PalavraChave(), _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.PENDENTE));
        }

        [Test]
        public void Dado_Marcar_Palavra_Chave_Para_Ser_Cancelada_Em_Que_O_Documento_Não_Esteja_Pendente_Ou_Em_Análise_Ou_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .Criar();
            documento.Palavras.Add(palavra);
            documento.SituacaoValorID = ESituacaoGeDoc.CANCELADO;

            documento.MarcarPalavraChaveParaSerCancelada(palavra.GeDocPalavraChaveID, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Palavra_Chave_Para_Ser_Cancelada_Em_Que_O_Documento_Não_Possua_A_Palavra_Chave_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.CANCELADA)
                .Criar();
            documento.Palavras.Add(palavra);

            documento.MarcarPalavraChaveParaSerCancelada(palavra.GeDocPalavraChaveID, _usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Palavra_Chave_Para_Ser_Cancelada_Realizada_O_Documento_Deve_Possuir_Palavra_Chave_Marcada_Para_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            documento.Palavras.Add(palavra);

            documento.MarcarPalavraChaveParaSerCancelada(palavra.GeDocPalavraChaveID, _usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.Cancelada));
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Em_Que_O_Documento_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documento.Palavras.Add(palavra);
            documento.SituacaoValorID = ESituacaoGeDoc.EM_ANÁLISE;

            documento.InformarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Então_A_Palavra_Chave_Deve_Ser_Ativado()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documento.Palavras.Add(palavra);

            documento.InformarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.All(n => n.SituacaoValorID == ESituacaoGeDocPalavra.ATIVA));
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Pendente_Marcado_Para_Ser_Cancelada_Então_A_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlteracao();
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

            documento.InformarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_Em_Que_O_Documento_Possua_Palavra_Chave_Ativa_Marcado_Para_Ser_Cancelada_Então_A_Palavra_Chave_Deve_Ser_Cancelada()
        {
            var documento = DocumentoValidoParaAlteracao();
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

            documento.InformarPalavraChave(_usuarioLogado.UsuarioID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documento.Palavras.Any(n => n.SituacaoValorID == ESituacaoGeDocPalavra.CANCELADA));
        }

        [Test]
        public void Dado_Informar_Palavra_Chave_Realizada_A_Última_Ação_Do_Documento_Deve_Ser_Passo2_Palavra_Chave()
        {
            var documento = DocumentoValidoParaAlteracao();
            var palavra = GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(PalavraChave())
                .ComSituacao(ESituacaoGeDocPalavra.PENDENTE)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documento.Palavras.Add(palavra);

            documento.InformarPalavraChave(_usuarioLogado.UsuarioID);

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
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documento.Palavras.Add(palavra);

            documento.InformarPalavraChave(_usuarioLogado.UsuarioID);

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
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            documento.Palavras.Add(palavra);

            documento.InformarPalavraChave(_usuarioLogado.UsuarioID);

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