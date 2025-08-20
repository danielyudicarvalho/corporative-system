namespace Test.Logic.Modules.Service.Financeiro.Boleto.BancoBrasil
{
    using Builders.Financeiro.Boleto.BancoBrasil;
    using global::Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System.Net;
    using static System.DateTime;

    [TestFixture]
    public class InserirLogBoletoBancoBrasilTest : BaseServiceTest
    {
        private readonly IBoletoBancoBrasilLogApiService _service;

        public InserirLogBoletoBancoBrasilTest()
        {
            var repository = new Mock<IBoletoBancoBrasilLogApiRepository>();

            repository.Setup(_ => _.Inserir(It.IsAny<BoletoBancoBrasilLogApi>())).Returns(true);

            _service = new BoletoBancoBrasilLogApiService(repository.Object);
        }

        [Test]
        public void Dado_Inserir_Log_Em_Que_A_Ação_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var logApi = LogValidoParaInsercao();

            var log = _service.InserirLog(null, logApi.Json, logApi.Url, _usuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Log_Em_Que_A_Ação_Seja_Inválida_Deve_Retornar_Quebra_De_Regra()
        {
            var logApi = LogValidoParaInsercao();

            var log = _service.InserirLog("Teste", logApi.Json, logApi.Url, _usuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Log_Em_Que_A_Url_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var logApi = LogValidoParaInsercao();

            var log = _service.InserirLog(logApi.Acao, logApi.Json, null, _usuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Log_Em_Que_O_JSON_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var logApi = LogValidoParaInsercao();

            var log = _service.InserirLog(logApi.Acao, null, logApi.Url, _usuarioLogado);

            Assert.False(log.EhValido, log.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Log_Realizado_As_Informações_Inseridas_Devem_Ser_Validas()
        {
            var logApi = LogValidoParaInsercao();
            var log = _service.InserirLog(logApi.Acao, logApi.Json, logApi.Url, HttpStatusCode.OK, _usuarioLogado);

            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(logApi.Acao, log.Acao);
            Assert.AreEqual(logApi.Json, log.Json);
            Assert.AreEqual(logApi.Url, log.Url);
            Assert.AreEqual(HttpStatusCode.OK, log.StatusCode);

        }

        [Test]
        public void Dado_Inserir_Log_Realizado_Os_Campos_De_Cadastro_Devem_Ser_Validos()
        {
            var logApi = LogValidoParaInsercao();

            var log = _service.InserirLog(logApi.Acao, logApi.Json, logApi.Url, _usuarioLogado);

            Assert.True(log.EhValido, log.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, log.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, log.UsuarioCadastroID);
        }

        private BoletoBancoBrasilLogApi LogValidoParaInsercao()
        {
            return BoletoBancoBrasilLogApiBuilder
                .CriarUmNovoLog()
                .ComAcao(BoletoBancoBrasilLogApi.AcaoBaixar)
                .ComUrl("url")
                .ComJson("json")
                .Criar();
        }
    }
}