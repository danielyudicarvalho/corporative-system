namespace Test.Logic.Modules.Domain.GestaoDocumento
{
    using Builders.GestaoDocumento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class GeDocPalavraChaveTest : BaseDomainTest
    {
        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Descrição_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var palavraChave = PalavraChaveValida();
            palavraChave.Descricao = null;

            palavraChave.EstadoValido();

            Assert.False(palavraChave.EhValido, palavraChave.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Situação_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var palavraChave = PalavraChaveValida();
            palavraChave.SituacaoValorID = 0;

            palavraChave.EstadoValido();

            Assert.False(palavraChave.EhValido, palavraChave.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Usuário_De_Cadastro_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var palavraChave = PalavraChaveValida();
            palavraChave.UsuarioCadastroID = 0;

            palavraChave.EstadoValido();

            Assert.False(palavraChave.EhValido, palavraChave.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Cadastro_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var palavraChave = PalavraChaveValida();
            palavraChave.DataCadastro = MinValue;

            palavraChave.EstadoValido();

            Assert.False(palavraChave.EhValido, palavraChave.ObterMensagensPorExtenso());
        }

        private GeDocPalavraChave PalavraChaveValida()
        {
            return GeDocPalavraChaveBuilder
                .CriarUmaNovaGeDocPalavraChave()
                .ComDescricao("Palavra")
                .ComSituacao(ESituacaoGeDocPalavraChave.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();

        }
    }
}