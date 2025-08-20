namespace Test.Logic.Modules.Domain.Autenticacao.Usuario
{
    using Builders.Autenticacao.Usuario;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class UsuarioTest
    {
        [Test]
        public void Dado_Adicionar_Configuração_Notificação_Em_Que_O_Tipo_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var usuario = UsuarioCompleto();
            var configuracoes = ConfiguracoesValidas();
            configuracoes.First().TipoValorID = 0;

            usuario.AdicionarConfiguracaoNotificacao(configuracoes);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Configuração_De_Notificação_Realizada_O_Usuário_Deve_Possuir_Configurações_De_Notificação()
        {
            var usuario = UsuarioCompleto();

            usuario.AdicionarConfiguracaoNotificacao(ConfiguracoesValidas());

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.ConfiguracoesNotificacaoAtivas.Any());
        }

        [Test]
        public void Dado_Adicionar_Configuração_De_Notificação_Realizada_As_Configurações_De_Notificação_Deve_Corresponder_As_Informadas_Pelo_Usuário()
        {
            var configuracoes = ConfiguracoesValidas();
            var usuario = UsuarioCompleto();

            usuario.AdicionarConfiguracaoNotificacao(configuracoes);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.AreEqual(configuracoes.Count, usuario.ConfiguracoesNotificacaoAtivas.Count());
            Assert.True(configuracoes.All(config => usuario.ConfiguracoesNotificacaoAtivas.Any(c => c.TipoValorID == config.TipoValorID
                && c.ReceberNotificacaoSistema == config.ReceberNotificacaoSistema
                && c.ReceberNotificacaoEmail == config.ReceberNotificacaoEmail)));
        }

        [Test]
        public void Dado_Adicionar_Configuração_Notificação_Realizado_Em_Que_A_Configuração_De_Notificação_Já_Exista_E_A_Nova_Seja_Diferente_A_Anterior_Deve_Ser_Cancelada()
        {
            var usuario = UsuarioCompleto();

            usuario.AdicionarConfiguracaoNotificacao(ConfiguracoesValidas());

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.ConfiguracoesNotificacaoCanceladas.Any());
        }

        private List<UsuarioConfiguracaoNotificacao> ConfiguracoesValidas()
        {
            var configuracaoNotificacao = UsuarioConfiguracaoNotificacaoBuilder
                .CriarUmNovoUsuarioConfiguracaoNotificacao()
                .ComTipo(ETipoConfiguracaoNotificacao.Diária)
                .RecebendoNotificacaoPorEmail()
                .RecebendoNotificacaoPorSistema()
                .ComDataCadastro(Now)
                .Criar();

            configuracaoNotificacao.ReceberNotificacaoSistema = !UsuarioCompleto().ConfiguracoesNotificacaoAtivas.Any(c => c.ReceberNotificacaoSistema);
            configuracaoNotificacao.ReceberNotificacaoEmail = !UsuarioCompleto().ConfiguracoesNotificacaoAtivas.Any(c => c.ReceberNotificacaoEmail);
            return new List<UsuarioConfiguracaoNotificacao> { configuracaoNotificacao };
        }
    }
}