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
    using Test.Logic.Builders.Reuniao.Pauta;
    using Test.Logic.Builders.Reuniao.Votacao;

    [TestFixture]
    public class EditarAgendaReuniaoTest : BaseServiceTest
    {
        private readonly Mock<IAgendaReuniaoRepository> repository;
        private readonly IAgendaReuniaoService service;

        public EditarAgendaReuniaoTest()
        {
            repository = new Mock<IAgendaReuniaoRepository>();

            repository.Setup(x => x.Atualizar(It.IsAny<AgendaReuniao>())).Returns(true);

            service = new AgendaReuniaoService(repository.Object);
        }

        [Test]
        public void Ao_Editar_Agenda_Reuniao_E_Não_For_Possível_Obter_A_Agenda_Do_BD_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var agenda = service.Editar(AgendaReuniaoTelaValida(), _usuarioLogado);

            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Agenda_Reuniao_E_A_Mesma_Não_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var agendaBD = AgendaReuniaoBDValida();
            agendaBD.SituacaoValorID = ESituacaoAgendaReuniao.CANCELADA;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agendaBD);

            var agenda = service.Editar(AgendaReuniaoTelaValida(), _usuarioLogado);

            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Agenda_Reuniao_E_Ja_Existir_Um_Agendamento_Para_O_Período_Da_Mesma_Finalidade_E_Area_Retornar_Quebra_De_Regra()
        {
            var agendaTela = AgendaReuniaoTelaValida();
            agendaTela.Numero = "123";
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(true);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(),It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Editar(agendaTela, _usuarioLogado);

            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Agenda_Reuniao_E_O_Numero_Ja_Estiver_Cadastrado_Retornar_Quebra_De_Regra()
        {
            var agendaTela = AgendaReuniaoTelaValida();
            agendaTela.Numero = "123";
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(true);
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var agenda = service.Editar(agendaTela, _usuarioLogado);

            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Editar_Agenda_Reuniao_E_A_Mesma_Possuir_Reuniao_Diferente_De_Cancelada_Retornar_Quebra_De_Regra()
        {
            var agendaTela = AgendaReuniaoTelaValida();
            var agendaBD = AgendaReuniaoBDValida();
            agendaBD.Pautas.Add(ReuniaoPautaBuilder.CriarUmaNovaPauta().ComSituacao(ESituacaoReuniaoPauta.ATIVA).AdicionarReuniao(ReuniaoBuilder.CriarUmaNovaReuniao().ComSituacao(ESituacaoReuniao.EM_ANDAMENTO).Criar()).Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agendaBD);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(true);
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var agenda = service.Editar(agendaTela, _usuarioLogado);
            Assert.False(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Agenda_Reuniao_E_A_Mesma_Possuir_Reuniao_Cancelada_Retornar_Sucesso()
        {
            var agendaTela = AgendaReuniaoTelaValida();
            var agendaBD = AgendaReuniaoBDValida();
            agendaBD.Pautas.Add(ReuniaoPautaBuilder.CriarUmaNovaPauta().ComSituacao(ESituacaoReuniaoPauta.ATIVA).AdicionarReuniao(ReuniaoBuilder.CriarUmaNovaReuniao().ComSituacao(ESituacaoReuniao.CANCELADA).Criar()).Criar());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agendaBD);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(true);
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var agenda = service.Editar(agendaTela, _usuarioLogado);
            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Agenda_Reuniao_E_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Editar(AgendaReuniaoTelaValida(), _usuarioLogado);

            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Agenda_Reuniao_A_Situação_Deve_Ser_ATIVO()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Editar(AgendaReuniaoTelaValida(), _usuarioLogado);

            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAgendaReuniao.ATIVO, agenda.SituacaoValorID);
        }

        [Test]
        public void Ao_Editar_Agenda_Reuniao_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Editar(AgendaReuniaoTelaValida(), _usuarioLogado);

            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, agenda.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Editar_Agenda_Reuniao_Deve_Possuir_Histórico()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaReuniaoBDValida());
            repository.Setup(x => x.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);
            repository.Setup(x => x.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>(), It.IsAny<ETipoReuniao?>())).Returns(false);

            var agenda = service.Editar(AgendaReuniaoTelaValida(), _usuarioLogado);

            var historico = agenda.Historicos.Last();
            Assert.True(agenda.EhValido, agenda.ObterMensagensPorExtenso());
            Assert.True(agenda.Historicos.Any());
            Assert.AreEqual(agenda.DataHoraInicio, historico.DataHoraInicio);
            Assert.AreEqual(agenda.DataHoraPrevisaoFim, historico.DataHoraPrevisaoFim);
            Assert.AreEqual(agenda.UsuarioAtualizacaoID, historico.UsuarioCadastroID);
        }

        private AgendaReuniao AgendaReuniaoTelaValida()
        {
            return AgendaReuniaoBuilder.CriarUmaNovaAgendaReuniao()
                .ComAgendaReuniaoID(5)
                .ComFinalidadeValorID(EFinalidadeReuniao.Gerentes)
                .ComDataHoraInicio(Now.AddMinutes(5))
                .ComDataHoraPrevisaoFim(Now.AddHours(3))
                .ComExercicio(Today.Year)
                .Criar();
        }
        private AgendaReuniao AgendaReuniaoBDValida()
        {
            return AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComAgendaReuniaoID(5)
                .ComFinalidadeValorID(EFinalidadeReuniao.Gerentes)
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