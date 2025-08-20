namespace Test.Logic.Modules.Domain.Tarefa.Apontamento
{
    using System;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Tarefa;
    using NUnit.Framework;
    using Test.Logic.Builders.Tarefa;
    using static System.DateTime;

    [TestFixture]
    public partial class ApontamentoTest
    {

        [Test]
        public void Ao_Inteirar_Um_Apontamento_E_Nao_Informar_A_Descricao_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoInteirarValido();
            apontamento.Descricao = null;

            Assert.False(apontamento.EstadoValidoIterar(), apontamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inteirar_Um_Apontamento_E_Nao_Informar_A_DataApontamento_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoInteirarValido();
            apontamento.DataApontamento = null;

            Assert.False(apontamento.EstadoValidoIterar(), apontamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inteirar_Um_Apontamento_E_A_DataApontamento_For_Futura_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoInteirarValido();
            apontamento.DataApontamento = Today.AddDays(1);

            Assert.False(apontamento.EstadoValidoIterar(), apontamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inteirar_Um_Apontamento_E_Nao_Informar_HoraGastaApontamento_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoInteirarValido();
            apontamento.HoraGastaApontamento = null;

            Assert.False(apontamento.EstadoValidoIterar(), apontamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inteirar_Um_Apontamento_E_Informar_HoraGastaApontamento_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoInteirarValido();
            apontamento.HoraGastaApontamento = new TimeSpan(0,0,0);

            Assert.False(apontamento.EstadoValidoIterar(), apontamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inteirar_Um_Apontamento_E_Informar_HoraGastaApontamento_Maior_Que_Horario_Do_Expediente_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoInteirarValido();
            apontamento.HoraGastaApontamento = apontamento.DuracaoExpediente.Add(new TimeSpan(0, 1, 0));

            Assert.False(apontamento.EstadoValidoIterar(), apontamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inteirar_Um_Apontamento_E_Nao_Informar_PrioridadeValorID_Retornar_Quebra_De_Regra()
        {
            var apontamento = ApontamentoInteirarValido();
            apontamento.PrioridadeValorID = null;

            Assert.False(apontamento.EstadoValidoIterar(), apontamento.ObterMensagensPorExtenso());
        }

        private Apontamento ApontamentoInteirarValido()
        {
            return ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComDescricao("Teste")
                .ComDataApontamento(Today)
                .ComHoraGastaApontamento(new TimeSpan(0,5,5))
                .ComPrioridade(EPrioridade.BAIXA)
                .Criar();
        }
    }
}