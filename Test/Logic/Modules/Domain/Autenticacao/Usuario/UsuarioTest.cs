namespace Test.Logic.Modules.Domain.Autenticacao.Usuario
{
    using Builders.Autenticacao.Usuario;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class UsuarioTest
    {
        [Test]
        public void Ao_Invocar_O_EstadoValido_E_O_Email_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var usu = UsuarioCompleto();
            usu.Email = null;

            Assert.False(usu.EstadoValido(), usu.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_O_Email_Estiver_Invalido_Preenchido_Retornar_Quebra_De_Regra()
        {
            var usu = UsuarioCompleto();
            usu.Email = "email";

            Assert.False(usu.EstadoValido(), usu.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_PessoaID_For_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var usu = UsuarioCompleto();
            usu.PessoaID = 0;

            Assert.False(usu.EstadoValido(), usu.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_SituaçãoSenhaID_For_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var usu = UsuarioCompleto();
            usu.SituacaoSenhaID = 0;

            Assert.False(usu.EstadoValido(), usu.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_SituaçãoUsuarioID_For_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var usu = UsuarioCompleto();
            usu.SituacaoUsuarioID = 0;

            Assert.False(usu.EstadoValido(), usu.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Todos_Campos_Validados_Estiverem_Preenchidos_Retornar_Sucesso()
        {
            var usu = UsuarioCompleto();

            Assert.True(usu.EstadoValido(), usu.ObterMensagensPorExtenso());
        }

        private Usuario UsuarioCompleto()
        {
            var configuracaoNotificacao = UsuarioConfiguracaoNotificacaoBuilder
                .CriarUmNovoUsuarioConfiguracaoNotificacao()
                .ComUsuarioConfiguracaoNotificacaoID(1)
                .ComTipo(ETipoConfiguracaoNotificacao.Diária)
                .RecebendoNotificacaoPorEmail()
                .RecebendoNotificacaoPorSistema()
                .ComDataCadastro(Now)
                .ComSituacao(ESituacaoUsuarioConfiguracaoNotificacao.ATIVA)
                .Criar();
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(2)
                .ComEmail("manuel@teste.com")
                .ComSenha("65656")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComSituacaoSenha(ESituacao.ATIVO)
                .AdicionarConfiguracaoNotificacao(configuracaoNotificacao)
                .Criar();
        }
    }
}