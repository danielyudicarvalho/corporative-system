using Domain.Logic.Interfaces.Repository.Modules.Administracao;
using Domain.Logic.Interfaces.Service.Modules.Administracao;
using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
using Domain.Logic.Services.Administracao;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Administracao;

namespace Test.Logic.Modules.Service.Administracao
{
    [TestFixture]
    public class VersaoTest
    {
        private readonly IVersaoService _service;
        private readonly Mock<IVersaoRepository> _repositorio;

        public VersaoTest()
        {
            var anexoService = new Mock<IAnexoService>();
            _repositorio = new Mock<IVersaoRepository>();

            _service = new VersaoService(_repositorio.Object, anexoService.Object);
        }

        [Test]
        public void Dado_Aplicativo_Com_Versão_Não_Cadastrada_No_Sistema_Ao_Tentar_Transmitir_Dados_Não_Deve_Permitir()
        {
            _repositorio.Setup(_ => _.ExisteVersaoMobile(It.IsAny<string>())).Returns(false);
            string versao = "11201803231425";

            bool podeTransmitir = _service.AplicativoPodeTransmitir(versao);

            Assert.False(podeTransmitir);
        }

        [Test]
        public void Dado_Aplicativo_Com_Versão_Cadastrada_No_Sistema_Ao_Tentar_Transmitir_Dados_Deve_Permitir()
        {
            _repositorio.Setup(_ => _.ExisteVersaoMobile(It.IsAny<string>())).Returns(true);
            string versao = "11201803231425";

            bool podeTransmitir = _service.AplicativoPodeTransmitir(versao);

            Assert.True(podeTransmitir);
        }

        [Test]
        public void Dado_Aplicativo_Com_Versão_Não_Ativa_No_Sistema_Ao_Tentar_Sincronizar_Dados_Não_Deve_Permitir()
        {
            var versao = VersaoBuilder.CriarUmaNovaVersao()
                .ComNome("11201803231425")
                .Criar();
            _repositorio.Setup(_ => _.ObterVersaoMobileAtiva()).Returns(versao);

            bool podeSincronizar = _service.AplicativoPodeSincronizar("11201803231426");

            Assert.False(podeSincronizar);
        }

        [Test]
        public void Dado_Aplicativo_Com_Versão_Ativa_No_Sistema_Ao_Tentar_Sincronizar_Dados_Deve_Permitir()
        {
            string nomeVersao = "11201803231426";
            var versao = VersaoBuilder.CriarUmaNovaVersao()
                .ComNome(nomeVersao)
                .Criar();
            _repositorio.Setup(_ => _.ObterVersaoMobileAtiva()).Returns(versao);

            bool podeSincronizar = _service.AplicativoPodeSincronizar(nomeVersao);

            Assert.True(podeSincronizar);
        }
    }
}