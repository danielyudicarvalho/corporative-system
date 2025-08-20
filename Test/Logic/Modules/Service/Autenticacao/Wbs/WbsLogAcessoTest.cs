namespace Test.Logic.Modules.Service.Autenticacao.Wbs
{
    using NUnit.Framework;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Services.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using Test.Logic.Builders.Autenticacao.Wbs;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using System;
    using Moq;

    [TestFixture]
    public class WbsLogAcessoTest
    {
        private readonly Mock<IWbsLogAcessoRepository> repository;
        private readonly Mock<IUsuarioWbsRepository> usuarioWbsRepository;
        private readonly IWbsLogAcessoService service;
        public WbsLogAcessoTest()
        {
            repository = new Mock<IWbsLogAcessoRepository>();
            repository.Setup(x => x.Inserir(It.IsAny<WbsLogAcesso>())).Returns(true);
            usuarioWbsRepository = new Mock<IUsuarioWbsRepository>();
            service = new WbsLogAcessoService(repository.Object,usuarioWbsRepository.Object);
        }

        [Test]
        public void Ao_Inserir_Um_Log_E_Nao_Informar_A_Chcave_De_Acesso_Retornar_Quebra_De_Regra()
        {
            var logView = LogAcessoView();
            logView.ChaveAcesso = null;

            var log = service.Inserir(logView);
            Assert.False(log.EhValido,log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Log_E_Nao_Informar_A_Url_Retornar_Quebra_De_Regra()
        {
            var logView = LogAcessoView();
            logView.Url = null;

            var log = service.Inserir(logView);
            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Log_E_Nao_Informar_O_Ip_Retornar_Quebra_De_Regra()
        {
            var logView = LogAcessoView();
            logView.Ip = null;

            var log = service.Inserir(logView);
            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Um_Log_E_Nao_Informar_A_Data_Do_Acesso_Retornar_Quebra_De_Regra()
        {
            var logView = LogAcessoView();
            logView.DataAcesso = DateTime.MinValue;

            var log = service.Inserir(logView);
            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Um_Log_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var logView = LogAcessoView();

            var log = service.Inserir(logView);
            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Log_E_A_Chave_De_Acesso_Pertencer_A_Um_Usuario_Wbs_O_Usuario_ID_Deve_Estar_Preenchido()
        {
            var logView = LogAcessoView();

            usuarioWbsRepository.Setup(x => x.ObterPorChaveDeAcesso(It.IsAny<Guid>())).Returns(UsuarioWbs());

            var log = service.Inserir(logView);
            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(UsuarioWbs().UsuarioWbsID,log.UsuarioWbsID);
        }

        [Test]
        public void Ao_Inserir_Um_Log_E_A_Chave_De_Acesso_Nao_For_Um_Guid_O_Usuario_ID_Deve_Estar_Nulo()
        {
            var logView = LogAcessoView();
            logView.ChaveAcesso = "123456";

            usuarioWbsRepository.Setup(x => x.ObterPorChaveDeAcesso(It.IsAny<Guid>())).Returns(UsuarioWbs());

            var log = service.Inserir(logView);
            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(null, log.UsuarioWbsID);
        }

        [Test]
        public void Ao_Inserir_Um_Log_E_A_Chave_De_Acesso_For_Um_Guid_Mas_Nao_Pertencer_A_Um_Usuario_Wbs_O_Usuario_ID_Deve_Estar_Nulo()
        {
            var logView = LogAcessoView();
            logView.ChaveAcesso = Guid.NewGuid().ToString();

            usuarioWbsRepository.Setup(x => x.ObterPorChaveDeAcesso(It.IsAny<Guid>()));

            var log = service.Inserir(logView);
            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(null, log.UsuarioWbsID);
        }

        [Test]
        public void Ao_Inserir_Um_Log_E_A_Chave_De_Acesso_Informada_Deve_Ser_A_Mesma_Informada()
        {
            var logView = LogAcessoView();
            logView.ChaveAcesso = Guid.NewGuid().ToString();

            usuarioWbsRepository.Setup(x => x.ObterPorChaveDeAcesso(It.IsAny<Guid>()));

            var log = service.Inserir(logView);
            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(logView.ChaveAcesso, log.ChaveAcesso);
        }

        [Test]
        public void Ao_Inserir_Um_Log_E_A_Url_Deve_Ser_A_Mesma_Informada()
        {
            var logView = LogAcessoView();
            usuarioWbsRepository.Setup(x => x.ObterPorChaveDeAcesso(It.IsAny<Guid>()));
            var log = service.Inserir(logView);
            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(logView.Url, log.Url);
        }


        [Test]
        public void Ao_Inserir_Um_Log_O_Ip_Deve_Ser_A_Mesmo_Informado()
        {
            var logView = LogAcessoView();

            usuarioWbsRepository.Setup(x => x.ObterPorChaveDeAcesso(It.IsAny<Guid>()));

            var log = service.Inserir(logView);
            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(logView.Ip, log.Ip);
        }


        [Test]
        public void Ao_Inserir_Um_Log_O_Parametro_Deve_Ser_A_Mesmo_Informado()
        {
            var logView = LogAcessoView();
            logView.ChaveAcesso = Guid.NewGuid().ToString();

            usuarioWbsRepository.Setup(x => x.ObterPorChaveDeAcesso(It.IsAny<Guid>()));

            var log = service.Inserir(logView);
            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(logView.Parametro, log.Parametro);
        }

        private WbsLogAcesso LogAcessoView()
        {
            return WbsLogAcessoBuilder
                .criarUmNovoWbsLogAcesso()
                .ComWbsChaveAcesso("742b8578-ca58-4a09-a70c-9948d03d0861")
                .ComIp("100.100.100.10")
                .ComParametro("Teste")
                .ComUrl("https://wcf/consulta")
                .ComDataAcesso(DateTime.Now)
                .Criar();
        }

        private UsuarioWbs UsuarioWbs()
        {
            return UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(new Guid( "742b8578-ca58-4a09-a70c-9948d03d0861"))
                .ComUsuarioWbsID(1)
                .Criar();
        }

    }
}
