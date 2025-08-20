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
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class InserirAgendaReuniaoTest : BaseServiceTest
    {
        private readonly Mock<IAgendaReuniaoRepository> repository;
        private readonly IAgendaReuniaoService service;

        public InserirAgendaReuniaoTest()
        {
            repository = new Mock<IAgendaReuniaoRepository>();

            repository.Setup(x => x.Inserir(It.IsAny<AgendaReuniao>())).Returns(true);

            service = new AgendaReuniaoService(repository.Object);
        }

        [Test]
        public void Ao_Inserir_Agenda_Reuniao_E_O_Estado_Do_Objeto_Não_Estiver_Valido_Retornar_Quebra_De_Regra()
        {
            var agendaTela = AgendaReuniaoTelaValida();
            agendaTela.FinalidadeValorID = 0;

            var agenda = service.Inserir(agendaTela, _usuarioLogado);

            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Agenda_Reuniao_E_Ja_Existir_Um_Agendamento_Para_O_Período_Da_Mesma_Finalizada_E_Area_Retornar_Quebra_De_Regra()
        {
            var agendaTela = AgendaReuniaoTelaValida();
            agendaTela.Numero = "123";
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(true);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Inserir(agendaTela, _usuarioLogado);

            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Agenda_Reuniao_E_O_Numero_Ja_Estiver_Cadastrado_Retornar_Quebra_De_Regra()
        {
            var agendaTela = AgendaReuniaoTelaValida();
            agendaTela.Numero = "123";
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(true);

            var agenda = service.Inserir(agendaTela, _usuarioLogado);

            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Agenda_Reuniao_E_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Inserir(AgendaReuniaoTelaValida(), _usuarioLogado);

            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Agenda_Reuniao_A_Situação_Deve_Ser_ATIVO()
        {
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Inserir(AgendaReuniaoTelaValida(), _usuarioLogado);

            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAgendaReuniao.ATIVO, agenda.SituacaoValorID);
        }

        [Test]
        public void Ao_Inserir_Agenda_Reuniao_O_Usuario_De_Cadastro_Deve_Ser_O_Logado()
        {
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Inserir(AgendaReuniaoTelaValida(), _usuarioLogado);

            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, agenda.UsuarioCadastroID);
        }

        [Test]
        public void Ao_Inserir_Agenda_Reuniao_Deve_Possuir_Histórico()
        {
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Inserir(AgendaReuniaoTelaValida(), _usuarioLogado);

            var historico = agenda.Historicos.Last();
            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
            Assert.True(agenda.Historicos.Any());
            Assert.AreEqual(agenda.TipoReuniaoValorID, historico.TipoReuniaoValorID);
            Assert.AreEqual(agenda.Numero, historico.Numero);
            Assert.AreEqual(agenda.DataHoraInicio, historico.DataHoraInicio);
            Assert.AreEqual(agenda.DataHoraPrevisaoFim, historico.DataHoraPrevisaoFim);
            Assert.AreEqual(agenda.SituacaoValorID, historico.SituacaoValorID);
            Assert.AreEqual(agenda.UsuarioCadastroID, historico.UsuarioCadastroID);
            Assert.AreEqual(agenda.Exercicio, historico.Exercicio);
        }

        private AgendaReuniao AgendaReuniaoTelaValida()
        {
            return AgendaReuniaoBuilder.CriarUmaNovaAgendaReuniao()
                .ComFinalidadeValorID(EFinalidadeReuniao.Gerentes)
                .ComDataHoraInicio(Now.AddMinutes(5))
                .ComDataHoraPrevisaoFim(Now.AddHours(3))
                .ComExercicio(Today.Year)
                .Criar();
        }
    }
}