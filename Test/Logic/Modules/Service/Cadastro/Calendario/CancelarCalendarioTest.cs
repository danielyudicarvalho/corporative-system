namespace Test.Logic.Modules.Service.Cadastro.Calendario
{
    using System;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro.Estrutura;
    public partial class CalendarioTest
    {
        [Test]
        public void Ao_Cancelar_Um_Calendario_E_Nao_For_Possivel_Obtelo_Na_Base_De_Dados_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));


            var calendario = service.Cancelar(0, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Cancelar_Um_Calendario_E_O_Mesmo_Estiver_Cancelado_Retornar_Quebra_De_Regra()
        {

            var calendarioBD = CalendarioValido();
            calendarioBD.SituacaoValorID = ESituacaoCalendario.CANCELADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendarioBD);

            var calendario = service.Cancelar(1, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Cancelar_Um_Calendario_E_O_Mesmo_Nao_Estiver_Vigente_Retornar_Quebra_De_Regra()
        {
            var calendarioBD = CalendarioValido();
            calendarioBD.DataFim = DateTime.Today.AddDays(-1);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendarioBD);

            var calendario = service.Cancelar(1, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Cancelar_Um_Calendario_E_O_Mesmo_Estiver_Vinculado_A_Estrutura_Basica_Ativa_Retornar_Quebra_De_Regra()
        {
            var calendarioBD = CalendarioValido();
            calendarioBD.EstruturasBasicasBasicas.Add(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComSituacaoValorID(ESituacaoEstruturaBasica.ATIVO).Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendarioBD);

            var calendario = service.Cancelar(1, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Cancelar_Um_Calendario_E_O_Mesmo_Estiver_Vinculado_A_Estrutura_Basica_Cancelada_A_Mesma_Deve_Ser_Cancelda()
        {
            var calendarioBD = CalendarioValido();
            calendarioBD.EstruturasBasicasBasicas.Add(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComSituacaoValorID(ESituacaoEstruturaBasica.CANCELADA).Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendarioBD);

            var calendario = service.Cancelar(1, usuarioLogado);

            Assert.True(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Cancelar_Um_Calendario_Do_Tipo_Atualização_Cadastral_Os_Perfis_Devem_Ser_Cancelados()
        {

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendario = service.Cancelar(1, usuarioLogado);

            Assert.True(calendario.EhValido, calendario.ObterMensagensPorExtenso());
            Assert.True(calendario.Perfis.All(t=>t.SituacaoValorID == ESituacaoCalendario.CANCELADO));

        }


        [Test]
        public void Ao_Cancelar_Um_Calendario_O_Mesmo_Deve_Ficar_Cancelado()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            var calendario = service.Cancelar(1, usuarioLogado);

            Assert.True(calendario.EhValido, calendario.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCalendario.CANCELADO, calendario.SituacaoValorID);
            Assert.AreEqual(usuarioLogado.UsuarioID, calendario.UsuarioAtualizacaoID);
            Assert.AreEqual(DateTime.Today, calendario.DataAtualizacao.Value.Date);
        }
    }
}
