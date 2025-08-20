using Test.Logic.Builders.Autenticacao.Usuario;

namespace Test.Logic.Modules.Service.Autenticacao
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Services.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class ValidarChaveAcessoEUrlUsuarioWbsTest
    {
        private readonly IUsuarioWbsService _service;
        private readonly Mock<IUsuarioWbsRepository> _repositorioUsuarioWbs;

        public ValidarChaveAcessoEUrlUsuarioWbsTest()
        {
            _repositorioUsuarioWbs = new Mock<IUsuarioWbsRepository>();
            _service = new UsuarioWbsService(_repositorioUsuarioWbs.Object);
        }

        [Test]
        public void Dada_Uma_Chave_De_Acesso_Que_Não_Exista_Na_Base_De_Dados_Do_Crea_Não_Deve_Permitir_A_Consulta()
        {
            _repositorioUsuarioWbs.Setup(_ => _.ObterPorChaveDeAcesso(It.IsAny<Guid>()));

            var usuarioWbs = _service.ValidarChaveAcessoEUrl(Guid.NewGuid().ToString(), "url");

            Assert.False(usuarioWbs.EhValido, usuarioWbs.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Chave_De_Acesso_Com_Formato_Inválida_Não_Deve_Permitir_A_Consulta()
        {
            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .AdicionarUrl(usuarioWbsUrl)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            _repositorioUsuarioWbs.Setup(_ => _.ObterPorChaveDeAcesso(It.IsAny<Guid>())).Returns(usuarioWbs);

            usuarioWbs = _service.ValidarChaveAcessoEUrl("123456", usuarioWbsUrl.Url);

            Assert.False(usuarioWbs.EhValido, usuarioWbs.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Chave_De_Acesso_Com_Formato_Válida_E_Com_Url_Vazia_Ou_Nula_Não_Deve_Permitir_A_Consulta()
        {
            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .AdicionarUrl(usuarioWbsUrl)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            _repositorioUsuarioWbs.Setup(_ => _.ObterPorChaveDeAcesso(It.IsAny<Guid>())).Returns(usuarioWbs);

            usuarioWbs = _service.ValidarChaveAcessoEUrl(usuarioWbs.ChaveAcesso.ToString(), null);

            Assert.False(usuarioWbs.EhValido, usuarioWbs.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Chave_De_Acesso_Que_Exista_Na_Base_De_Dados_Do_Crea_Com_A_Situação_Diferente_De_Ativa_Não_Deve_Permitir_A_Consulta()
        {
            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .AdicionarUrl(usuarioWbsUrl)
                .ComSituacao(ESituacao.INATIVO)
                .Criar();
            _repositorioUsuarioWbs.Setup(_ => _.ObterPorChaveDeAcesso(It.IsAny<Guid>())).Returns(usuarioWbs);

            usuarioWbs = _service.ValidarChaveAcessoEUrl(usuarioWbs.ChaveAcesso.ToString(), usuarioWbsUrl.Url);

            Assert.False(usuarioWbs.EhValido, usuarioWbs.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Chave_De_Acesso_Que_Exista_Na_Base_De_Dados_Do_Crea_Com_A_Situação_Ativa_Sem_Permissão_Na_Url_Informada_Ativa_Não_Deve_Permitir_A_Consulta()
        {
            var url = "urllllllllllllll";
            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .ComSituacao(ESituacao.ATIVO)
                 .AdicionarUrl(usuarioWbsUrl)
                .Criar();
            _repositorioUsuarioWbs.Setup(_ => _.ObterPorChaveDeAcesso(It.IsAny<Guid>())).Returns(usuarioWbs);

            usuarioWbs = _service.ValidarChaveAcessoEUrl(usuarioWbs.ChaveAcesso.ToString(), url);

            Assert.False(usuarioWbs.EhValido, usuarioWbs.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Chave_De_Acesso_Que_Exista_Na_Base_De_Dados_Do_Crea_Com_A_Situação_Ativa_Com_Permissão_Na_Url_Informada_Não_Ativa_Não_Deve_Permitir_A_Consulta()
        {
            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComSituacao(ESituacao.INATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .ComSituacao(ESituacao.ATIVO)
                 .AdicionarUrl(usuarioWbsUrl)
                .Criar();
            _repositorioUsuarioWbs.Setup(_ => _.ObterPorChaveDeAcesso(It.IsAny<Guid>())).Returns(usuarioWbs);

            usuarioWbs = _service.ValidarChaveAcessoEUrl(usuarioWbs.ChaveAcesso.ToString(), usuarioWbsUrl.Url);

            Assert.False(usuarioWbs.EhValido, usuarioWbs.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Chave_De_Acesso_Que_Exista_Na_Base_De_Dados_Do_Crea_Com_A_Situação_Ativa_Com_Permissão_Na_Url_Informada_Ativa_Deve_Permitir_A_Consulta()
        {
            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .AdicionarUrl(usuarioWbsUrl)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            _repositorioUsuarioWbs.Setup(_ => _.ObterPorChaveDeAcesso(It.IsAny<Guid>())).Returns(usuarioWbs);

            usuarioWbs = _service.ValidarChaveAcessoEUrl(usuarioWbs.ChaveAcesso.ToString(), usuarioWbsUrl.Url);

            Assert.True(usuarioWbs.EhValido, usuarioWbs.ObterMensagensPorExtenso());
        }
    }
}
