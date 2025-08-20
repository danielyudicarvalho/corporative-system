namespace Test.Logic.Modules.Service.Autenticacao.Metodo
{
    using Builders.Autenticacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Services.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class AtribuirAliasMetodoServiceTest
    {
        private readonly IMetodoService _service;
        private readonly Mock<IMetodoRepository> _repository;
        private readonly UsuarioLogado _usuarioLogado;

        public AtribuirAliasMetodoServiceTest()
        {
            _repository = new Mock<IMetodoRepository>();
            _usuarioLogado = new UsuarioLogado { UsuarioID = 100 };

            _repository.Setup(_ => _.Atualizar(It.IsAny<Metodo>())).Returns(true);

            _service = new MetodoService(_repository.Object);
        }

        [Test]
        public void Dado_Método_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Atribuir_Aliás()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var metodo = _service.AtribuirAlias(MetodoAtribuirAliasTela(), _usuarioLogado);

            Assert.False(metodo.EhValido, metodo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Método_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Atribuir_Aliás()
        {
            var metodo = MetodoValido();
            metodo.SituacaoID = ESituacao.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(metodo);

            metodo = _service.AtribuirAlias(MetodoAtribuirAliasTela(), _usuarioLogado);

            Assert.False(metodo.EhValido, metodo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Método_Que_Não_Tenha_Informado_Aliás_Não_Deve_Permitir_Atribuir_Aliás()
        {
            var metodo = MetodoValido();
            var metodoAtribuirAlias = MetodoAtribuirAliasTela();
            metodoAtribuirAlias.Alias = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(metodo);

            metodo = _service.AtribuirAlias(metodoAtribuirAlias, _usuarioLogado);

            Assert.False(metodo.EhValido, metodo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Atribuição_De_Aliás_Realizada_O_Campo_Alias_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var metodo = MetodoValido();
            var metodoAtribuirAlias = MetodoAtribuirAliasTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(metodo);

            metodo = _service.AtribuirAlias(metodoAtribuirAlias, _usuarioLogado);

            Assert.True(metodo.EhValido, metodo.ObterMensagensPorExtenso());
            Assert.AreEqual(metodoAtribuirAlias.Alias, metodo.Alias);
        }

        [Test]
        public void Dada_Atribuição_De_Aliás_Realizada_O_Método_Deve_Possuir_Informações_De_Atualização()
        {
            var metodo = MetodoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(metodo);

            metodo = _service.AtribuirAlias(MetodoAtribuirAliasTela(), _usuarioLogado);

            Assert.True(metodo.EhValido, metodo.ObterMensagensPorExtenso());
            Assert.True(metodo.DataAtualizacao.HasValue);
            Assert.True(metodo.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, metodo.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, metodo.UsuarioAtualizacaoID);
        }

        private Metodo MetodoAtribuirAliasTela()
        {
            return MetodoBuilder
                .CriarUmNovoMetodo()
                .ComMetodoID(10)
                .ComAlias("Alias")
                .Criar();
        }
        private Metodo MetodoValido()
        {
            return MetodoBuilder
                .CriarUmNovoMetodo()
                .ComMetodoID(10)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
        }
    }
}