namespace Test.Logic.Modules.Domain.GestaoDocumento
{
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class GeDocPalavraTest : BaseDomainTest
    {
        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Palavra_Chave_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var palavra = PalavraValida();
            palavra.PalavraChave = null;

            palavra.EstadoValido();

            Assert.False(palavra.EhValido, palavra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Palavra_Chave_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var palavra = PalavraValida();
            palavra.PalavraChave.SituacaoValorID = ESituacaoGeDocPalavraChave.CANCELADA;

            palavra.EstadoValido();

            Assert.False(palavra.EhValido, palavra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Situação_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var palavra = PalavraValida();
            palavra.SituacaoValorID = 0;

            palavra.EstadoValido();

            Assert.False(palavra.EhValido, palavra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Usuário_De_Cadastro_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var palavra = PalavraValida();
            palavra.UsuarioCadastroID = 0;

            palavra.EstadoValido();

            Assert.False(palavra.EhValido, palavra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Cadastro_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var palavra = PalavraValida();
            palavra.DataCadastro = MinValue;

            palavra.EstadoValido();

            Assert.False(palavra.EhValido, palavra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Palavra_Para_Ser_Cancelada_Em_Que_O_Nível_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var palavra = PalavraValida();
            palavra.SituacaoValorID = ESituacaoGeDocPalavra.CANCELADA;

            palavra.MarcarParaSerCancelada(_usuarioLogado.UsuarioID);

            Assert.False(palavra.EhValido, palavra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Palavra_Para_Ser_Cancelada_Realizado_O_Campo_Cancelado_Do_Nível_De_Acesso_Deve_Ser_True()
        {
            var palavra = PalavraValida();

            palavra.MarcarParaSerCancelada(_usuarioLogado.UsuarioID);

            Assert.True(palavra.EhValido, palavra.ObterMensagensPorExtenso());
            Assert.True(palavra.Cancelada);
        }

        [Test]
        public void Dado_Marcar_Palavra_Para_Ser_Cancelada_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var palavra = PalavraValida();

            palavra.MarcarParaSerCancelada(_usuarioLogado.UsuarioID);

            Assert.True(palavra.EhValido, palavra.ObterMensagensPorExtenso());
            Assert.True(palavra.DataAtualizacao.HasValue);
            Assert.True(palavra.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, palavra.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, palavra.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Cancelar_Nível_De_Acesso_Em_Que_O_Nível_Não_Esteja_Pendente_Ou_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var palavra = PalavraValida();
            palavra.SituacaoValorID = ESituacaoGeDocPalavra.CANCELADA;

            palavra.Cancelar(_usuarioLogado.UsuarioID);

            Assert.False(palavra.EhValido, palavra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Nível_De_Acesso_Realizado_Situação_Do_Nível_Deve_Ser_Cancelado()
        {
            var palavra = PalavraValida();

            palavra.Cancelar(_usuarioLogado.UsuarioID);

            Assert.True(palavra.EhValido, palavra.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDocPalavra.CANCELADA, palavra.SituacaoValorID);
        }

        [Test]
        public void Dado_Ativar_Nível_De_Acesso_Em_Que_O_Nível_Não_Esteja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var palavra = PalavraValida();
            palavra.SituacaoValorID = ESituacaoGeDocPalavra.CANCELADA;

            palavra.Ativar(_usuarioLogado.UsuarioID);

            Assert.False(palavra.EhValido, palavra.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Ativar_Nível_De_Acesso_Realizado_Situação_Do_Nível_Deve_Ser_Ativo()
        {
            var palavra = PalavraValida();
            palavra.SituacaoValorID = ESituacaoGeDocPalavra.PENDENTE;

            palavra.Ativar(_usuarioLogado.UsuarioID);

            Assert.True(palavra.EhValido, palavra.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDocPalavra.ATIVA, palavra.SituacaoValorID);
        }

        private GeDocPalavra PalavraValida()
        {
            var palavraChave = GeDocPalavraChaveBuilder
                .CriarUmaNovaGeDocPalavraChave()
                .ComDescricao("Palavra")
                .ComGeDocPalavraChaveID(10)
                .ComSituacao(ESituacaoGeDocPalavraChave.ATIVA)
                .Criar();
            return GeDocPalavraBuilder
                .CriarUmaNovaGeDocPalavra()
                .ComPalavraChave(palavraChave)
                .ComSituacao(ESituacaoGeDocPalavra.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}