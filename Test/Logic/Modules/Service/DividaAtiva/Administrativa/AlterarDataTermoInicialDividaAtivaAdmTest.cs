namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa
{
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AlterarDataTermoInicialDividaAtivaAdmTest : BaseServiceTest
    {
        private IAlterarDataTermoInicialDividaAtivaAdmService _service;
        private readonly Mock<IDividaAtivaRepository> _repository;

        public AlterarDataTermoInicialDividaAtivaAdmTest()
        {
            _repository = new Mock<IDividaAtivaRepository>();
            var feriadoRepository = new Mock<IFeriadoRepository>();
            var inpcService = new Mock<IINPCService>();
            var restricaoRepository = new Mock<IRestricaoRepository>();
            var calculoDataTermoInicialDividaAtivaAIService = new Mock<ICalculoDataTermoInicialDividaAtivaAIService>();

            inpcService.Setup(x => x.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(26);
            _repository.Setup(x => x.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);

            _service = new AlterarDataTermoInicialDividaAtivaAdmService(_repository.Object, feriadoRepository.Object, inpcService.Object, restricaoRepository.Object, calculoDataTermoInicialDividaAtivaAIService.Object);
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_E_Nao_For_Possivel_Obter_A_Divida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var divida = _service.AlterarDataTermoInicial(1, "teste", Today, Today, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_E_O_Tipo_Do_Processo_Nao_For_De_Auto_De_Infracao_Retornar_Quebra_De_Regra()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            diviaBD.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, "teste", Today, Today, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_E_A_Situacao_Nao_For_Gerada_Ou_CADIN_Ou_Carta_De_Cobranca_Retornar_Quebra_De_Regra()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            diviaBD.SituacaoValorID = ESituacaoDividaAtiva.CDA_GERADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, "teste", Today, Today, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_E_A_Situacao_Do_Processo_ADM_Nao_For_Ativo_Retornar_Quebra_De_Regra()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            diviaBD.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, "teste", Today, Today, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_E_Nao_Informar_A_Justificativa_Retornar_Quebra_De_Regra()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, string.Empty, Today, Today, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_E_A_Data_Do_Termo_Inicial_For_Igual_A_Atual_Retornar_Quebra_De_Regra()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, "teste", Today.AddDays(-1), Today, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_E_A_Data_Do_Termo_Inicial_Nao_For_Informada_Retornar_Quebra_De_Regra()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, "teste", MinValue, Today, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_E_A_Data_Do_Jurus_Nao_For_Informada_Retornar_Quebra_De_Regra()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, "teste", Today.AddDays(-16), MinValue, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_E_A_Data_De_Inicio_For_Maior_Que_Recebimento_Retornar_Quebra_De_Regra()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, "teste", Today, Today, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, "teste", Today.AddDays(-16), Today, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_A_Data_Do_Termo_Inicial_A_Mesma_Deve_Possuior_Um_Historioc_Com_A_Data_Anterior_E_A_Data_Atual_Gravadas()
        {
            var diviaBD = DividaValidaAtualizarDataTermo();
            var dataAnterior = diviaBD.DividaAtivaAI.DataTermoInicial;
            var dataTermo = Today.AddDays(-16);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diviaBD);

            var divida = _service.AlterarDataTermoInicial(1, "teste", dataTermo, Today, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(dataAnterior, divida.Historicos.Last().DataAnteriorTermoInicial);
            Assert.AreEqual(dataTermo, divida.Historicos.Last().DataTermoInicial);
            Assert.AreEqual(EAcaoDividaAtiva.Alterar_Data_do_Termo_Inicial, divida.Historicos.Last().AcaoValorID);
        }

        private DividaAtiva DividaValidaAtualizarDataTermo()
        {
            var divida = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComDataRecebimento(Today.AddDays(-15))
                .ComDividaAtivaID(1)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(15)
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .Criar())
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDividaAtivaAI(DividaAtivaAIBuilder
                    .CriarUmaNovaDividaAtivaAI()
                    .ComDataRecebimentoAR(Today.AddDays(-70))
                    .ComValorOriginal(500)
                    .ComValorDevido(600)
                    .ComDataTermoInicial(Today.AddDays(-1))
                    .Criar())
                .Criar();

            divida.DividaAtivaAI.DividaAtiva = divida;

            return divida;
        }
    }
}