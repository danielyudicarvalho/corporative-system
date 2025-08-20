namespace Test.Logic.Modules.Service.Autenticacao.Usuario
{
    using Builders.Autenticacao.Usuario;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class UsuarioServiceTest
    {
        [Test]
        public void Dado_Inserir_Configuração_De_Notificação_Em_Que_O_Usuário_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var usuario = _service.InserirConfiguracaoNotificacao(ConfiguracoesNotificacaoTela(), _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configuração_De_Notificação_Realizada_O_Usuário_Deve_Possuir_Configurações_De_Notificação()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioValido());

            var usuario = _service.InserirConfiguracaoNotificacao(ConfiguracoesNotificacaoTela(), _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.ConfiguracoesNotificacaoAtivas.Any());
        }

        [Test]
        public void Dado_Inserir_Configuração_De_Notificação_Realizada_As_Configurações_De_Notificação_Deve_Corresponder_As_Informadas_Pelo_Usuário()
        {
            var configuracoes = ConfiguracoesNotificacaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioValido());

            var usuario = _service.InserirConfiguracaoNotificacao(configuracoes, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.AreEqual(configuracoes.Count, usuario.ConfiguracoesNotificacaoAtivas.Count());
            Assert.True(configuracoes.All(config => usuario.ConfiguracoesNotificacaoAtivas.Any(c => c.TipoValorID == config.TipoValorID
             && c.ReceberNotificacaoSistema == config.ReceberNotificacaoSistema
             && c.ReceberNotificacaoEmail == config.ReceberNotificacaoEmail)));
        }

        [Test]
        public void Dado_Adicionar_Configuração_Notificação_Realizado_Em_Que_A_Configuração_De_Notificação_Já_Exista_O_Usuário_Deve_Possuir_Configuração_De_Notificação_Cancelada()
        {
            var configuracaoNotificacao = ConfiguracoesNotificacaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(UsuarioValido());

            var usuario = _service.InserirConfiguracaoNotificacao(configuracaoNotificacao, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
            Assert.True(usuario.ConfiguracoesNotificacaoCanceladas.Any());
        }

        private List<UsuarioConfiguracaoNotificacao> ConfiguracoesNotificacaoTela()
        {
            return new List<UsuarioConfiguracaoNotificacao>
            {
                UsuarioConfiguracaoNotificacaoBuilder
                    .CriarUmNovoUsuarioConfiguracaoNotificacao()
                    .ComTipo(ETipoConfiguracaoNotificacao.Diária)
                    .Criar()
            };
        }
        private Usuario UsuarioValido()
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
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome(_usuarioLogado.Nome)
                .AdicionarConfiguracaoNotificacao(configuracaoNotificacao)
                .Criar();
        }
    }
}