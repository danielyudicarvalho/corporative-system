namespace Test.Logic.Modules.Service.GestaoDocumento
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.GestaoDocumento;
    using global::Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using global::Domain.Logic.Interfaces.Service.Modules.GestaoDocumento;
    using global::Domain.Logic.Services.GestaoDocumento;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class GeDocPalavraChaveServiceTest : BaseServiceTest
    {
        private readonly IGeDocPalavraChaveService _service;
        private readonly Mock<IGeDocPalavraChaveRepository> _repository;

        public GeDocPalavraChaveServiceTest()
        {
            _repository = new Mock<IGeDocPalavraChaveRepository>();

            _repository.Setup(_ => _.Inserir(It.IsAny<GeDocPalavraChave>())).Returns(true);

            _service = new GeDocPalavraChaveService(_repository.Object);
        }

        [Test]
        public void Dado_Inserir_Palavra_Chave_Em_Que_Já_Exista_Palavra_Chave_Ativa_Com_A_Descrição_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            const string descricao = "Palavra";
            _repository.Setup(_ => _.ExistePalavraChaveAtivaPorDescricao(descricao)).Returns(true);

            var palavraChave = _service.Inserir(descricao, _usuarioLogado);

            Assert.False(palavraChave.EhValido, palavraChave.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Palavra_Chave_Realizado_A_Situação_Da_Palavra_Chave_Deve_Ser_Ativa()
        {
            const string descricao = "Palavra";
            _repository.Setup(_ => _.ExistePalavraChaveAtivaPorDescricao(descricao)).Returns(false);

            var palavraChave = _service.Inserir(descricao, _usuarioLogado);

            Assert.True(palavraChave.EhValido, palavraChave.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoGeDocPalavraChave.ATIVA, palavraChave.SituacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Palavra_Chave_Realizado_A_Descrição_Da_Palavra_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            const string descricao = "Palavra";
            _repository.Setup(_ => _.ExistePalavraChaveAtivaPorDescricao(descricao)).Returns(false);

            var palavraChave = _service.Inserir(descricao, _usuarioLogado);

            Assert.True(palavraChave.EhValido, palavraChave.ObterMensagensPorExtenso());
            Assert.AreEqual(descricao, palavraChave.Descricao);
        }

        [Test]
        public void Dado_Inserir_Palavra_Chave_Realizado_Os_Campos_De_Cadastro_Devem_Ser_Validos()
        {
            const string descricao = "Palavra";
            _repository.Setup(_ => _.ExistePalavraChaveAtivaPorDescricao(descricao)).Returns(false);

            var palavraChave = _service.Inserir(descricao, _usuarioLogado);

            Assert.True(palavraChave.EhValido, palavraChave.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, palavraChave.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, palavraChave.UsuarioCadastroID);
        }
    }
}