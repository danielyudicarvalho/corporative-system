using System;
using Domain.Logic.Entities.Financeiro;
using NUnit.Framework;
using Test.Logic.Builders.Financeiro;
using static System.DateTime;

namespace Test.Logic.Modules.Domain
{
    [TestFixture]
    public class INPCTest
    {
        [Test]
        public void Ao_Valiar_Periodo_Do_Calculo_E_A_Data_Inicial_For_Maior_Que_A_Data_Final_Retornar_Quebra_De_Regra()
        {
            var inpc = new INPC();

            var dataInicial = new DateTime(2017, 1, 1);

            var inpcs = INPCBuilder.CriarUmNovoInpcBuilder()
                .CriarUmaListaPorPeriodo(dataInicial, Today);

            inpc.ValidarPeriodoDoCalculo(Today, dataInicial, inpcs);

            Assert.False(inpc.EhValido,inpc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Valiar_Periodo_Do_Calculo_E_Quantidade_De_Meses_For_Maior_Que_A_Quantidade_De_Inpcs_Retornar_Quebra_De_Regra()
        {
            var inpc = new INPC();

            var dataInicial = new DateTime(2017, 1, 1);

            var inpcs = INPCBuilder.CriarUmNovoInpcBuilder()
                .CriarUmaListaPorPeriodo(new DateTime(2018,1,1), Today);

            inpc.ValidarPeriodoDoCalculo(dataInicial, Today, inpcs);

            Assert.False(inpc.EhValido, inpc.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Valiar_Periodo_Do_Calculo_E_Quantidade_De_Meses_For_Igual_A_Quantidade_De_Inpcs_Retornar_Sucesso()
        {
            var inpc = new INPC();

            var dataInicial = new DateTime(2017, 1, 1);

            var inpcs = INPCBuilder.CriarUmNovoInpcBuilder()
                .CriarUmaListaPorPeriodo(dataInicial, Today);

            inpc.ValidarPeriodoDoCalculo(dataInicial, Today, inpcs);

            Assert.True(inpc.EhValido, inpc.ObterMensagensPorExtenso());
        }
    }
}
