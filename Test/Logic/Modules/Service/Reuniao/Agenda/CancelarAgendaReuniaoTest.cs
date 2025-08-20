namespace Test.Logic.Modules.Service.Reuniao.Agenda
{
    using Builders.Reuniao.Agenda;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Reuniao.Agenda;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Agenda;
    using global::Domain.Logic.Interfaces.Service.Modules.Reuniao.Agenda;
    using global::Domain.Logic.Services.Reuniao.Agenda;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;
    using Test.Logic.Builders.Reuniao.Pauta;
    using Test.Logic.Builders.Reuniao.Votacao;

    [TestFixture]
    public class CancelarAgendaReuniaoTest : BaseServiceTest
    {
        private readonly Mock<IAgendaReuniaoRepository> repository;
        private readonly IAgendaReuniaoService service;

        public CancelarAgendaReuniaoTest()
        {
            repository = new Mock<IAgendaReuniaoRepository>();

            repository.Setup(x => x.Atualizar(It.IsAny<AgendaReuniao>())).Returns(true);

            service = new AgendaReuniaoService(repository.Object);
        }

        [Test]
        public void Ao_Cancelar_Agenda_Reuniao_E_Não_For_Possível_Obter_A_Agenda_Do_BD_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var agenda = service.Cancelar(1, _usuarioLogado);

            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Agenda_Reuniao_E_A_Mesma_Não_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var agendaBD = AgendaReuniaoBDValida();
            agendaBD.SituacaoValorID = ESituacaoAgendaReuniao.CANCELADA;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agendaBD);

            var agenda = service.Cancelar(1, _usuarioLogado);

            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Agenda_Reuniao_E_A_Mesma_Possuir_Pauta_Diferente_De_Cancelada_Retornar_Quebra_De_Regra()
        {

            var agendaBD = AgendaReuniaoBDValida();
            agendaBD.Pautas.Add(ReuniaoPautaBuilder.CriarUmaNovaPauta().ComSituacao(ESituacaoReuniaoPauta.ATIVA).Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agendaBD);


            var agenda = service.Cancelar(1, _usuarioLogado);
            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Agenda_Reuniao_E_A_Mesma_Possuir_Reuniao_Diferente_De_Cancelada_Retornar_Quebra_De_Regra()
        {
           
            var agendaBD = AgendaReuniaoBDValida();
            agendaBD.Pautas.Add(ReuniaoPautaBuilder.CriarUmaNovaPauta().ComSituacao(ESituacaoReuniaoPauta.ATIVA).AdicionarReuniao(ReuniaoBuilder.CriarUmaNovaReuniao().ComSituacao(ESituacaoReuniao.EM_ANDAMENTO).Criar()).Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agendaBD);
            

            var agenda = service.Cancelar(1, _usuarioLogado);
            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Agenda_Reuniao_E_A_Mesma_Possuir_Reuniao_Cancelada_Retornar_Sucesso()
        {

            var agendaBD = AgendaReuniaoBDValida();
            agendaBD.Pautas.Add(ReuniaoPautaBuilder.CriarUmaNovaPauta().ComSituacao(ESituacaoReuniaoPauta.CANCELADA).AdicionarReuniao(ReuniaoBuilder.CriarUmaNovaReuniao().ComSituacao(ESituacaoReuniao.CANCELADA).Criar()).Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agendaBD);


            var agenda = service.Cancelar(1, _usuarioLogado);
            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Agenda_Reuniao_E_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());
            

            var agenda = service.Cancelar(1, _usuarioLogado);

            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Agenda_Reuniao_A_Situação_Deve_Ser_CANCELADA()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());
            

            var agenda = service.Cancelar(1, _usuarioLogado);

            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAgendaReuniao.CANCELADA, agenda.SituacaoValorID);
        }

        [Test]
        public void Ao_Cancelar_Agenda_Reuniao_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());

            var agenda = service.Cancelar(1, _usuarioLogado);

            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, agenda.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Cancelar_Agenda_Reuniao_Deve_Possuir_Histórico()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());

            var agenda = service.Cancelar(1, _usuarioLogado);

            var historico = agenda.Historicos.Last();
            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
            Assert.True(agenda.Historicos.Any());
            Assert.AreEqual(ESituacaoAgendaReuniao.CANCELADA, historico.SituacaoValorID);
            Assert.AreEqual(agenda.UsuarioAtualizacaoID, historico.UsuarioCadastroID);
        }

        private AgendaReuniao AgendaReuniaoBDValida()
        {
            return AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComAgendaReuniaoID(1)
                .ComFinalidadeValorID(EFinalidadeReuniao.Plenária)
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .ComDataHoraInicio(Now.AddDays(-1))
                .ComDataHoraPrevisaoFim(Now.AddDays(-1).AddHours(3))
                .ComExercicio(Today.Year)
                .ComUsuarioCadastroID(5)
                .ComDataCadastro(Now.AddDays(-1))
                .Criar();
        }
    }
}