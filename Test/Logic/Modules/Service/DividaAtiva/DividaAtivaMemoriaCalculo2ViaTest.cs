namespace Test.Logic.Modules.Service.DividaAtiva
{
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaMemoriaCalculoTest
    {
        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_2_Via_E_Não_For_Possível_Obter_O_Critério_Retornar_Quebra_De_Regra()
        {
            _criterioRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(new List<INPC>());
            var dataInicio = new DateTime(2017, 3, 31);
            var valor = 512.54m;

            var calculo = _service.GerarMemoriaCalculoPara2Via(valor, dataInicio, Today, 0, _usuarioLogado);

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_2_Via_E_Não_For_Possível_Obter_O_Inpc_Retornar_Quebra_De_Regra()
        {
            _criterioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaTeste());
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(new List<INPC>());
            var dataInicio = new DateTime(2017, 3, 31);
            var valor = 512.54m;

            var calculo = _service.GerarMemoriaCalculoPara2Via(valor, dataInicio, Today, 1, _usuarioLogado);

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_2_Via_Retornar_O_Valor_Atualizado()
        {
            _criterioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var valor = 512.54m;

            var calculo = _service.GerarMemoriaCalculoPara2Via(valor, dataInicio, Today, 1, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_2_Via_O_Calculo_Deve_Possuir_Um_Acrescimo_De_INPC()
        {
            _criterioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var valor = 512.54m;

            var calculo = _service.GerarMemoriaCalculoPara2Via(valor, dataInicio, Today, 1, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Recalculo_INPC));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_2_Via_E_O_Periodo_For_Maior_Que_Trinta_Dias_O_Calculo_Deve_Possuir_Um_Acrescimo_De_Juros()
        {
            _criterioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var valor = 512.54m;

            var calculo = _service.GerarMemoriaCalculoPara2Via(valor, dataInicio, Today, 1, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros_Mora_2ª_Via));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_2_Via_E_O_Periodo_For_Menor_Que_Trinta_Dias_O_Calculo_Não_Deve_Possuir_Um_Acrescimo_De_Juros()
        {
            _criterioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaTeste());
            var dataInicio = Today.AddDays(-20);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var valor = 512.54m;

            var calculo = _service.GerarMemoriaCalculoPara2Via(valor, dataInicio, Today, 1, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.True(calculo.Acrescimos.All(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID != EAcrescimoDecrescimo.Juros));
        }

        [Test]
        public void Ao_Invocar_Gerar_Memoria_Calculo_2_Via_O_Valor_Atualizado_Deve_Ser_A_Somatoria_Dos_Acrescimos_Mais_O_Valor_Original()
        {
            _criterioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaTeste());
            var dataInicio = new DateTime(2017, 3, 31);
            _inpcRepository.Setup(x => x.ObterAtivosPorPeriodo(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(INPCBuilder.CriarUmNovoInpcBuilder().CriarUmaListaPorPeriodo(dataInicio, Today));
            var valor = 512.54m;

            var calculo = _service.GerarMemoriaCalculoPara2Via(valor, dataInicio, Today, 1, _usuarioLogado);

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
            Assert.AreEqual(calculo.ValorAtualizado, calculo.Acrescimos.Sum(x => x.Valor) + calculo.ValorOriginal);
        }
    }
}