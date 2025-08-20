using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Services.Reuniao.Agenda
{
    using Commons.Util;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Agenda;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Agenda;
    public class AgendaReuniaoService : BaseService<AgendaReuniao>, IAgendaReuniaoService
    {
        private readonly IAgendaReuniaoRepository repository;
        public AgendaReuniaoService(IAgendaReuniaoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public AgendaReuniao Cancelar(int id, UsuarioLogado usuarioLogado)
        {
            var agendamento = ObterPorID(id);

            if (!agendamento.EhValido) return agendamento;

            agendamento.Cancelar(usuarioLogado.UsuarioID);

            if(agendamento.EhValido && repository.Atualizar(agendamento))
                agendamento.AdicionarMensagem("Agendamento cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
                agendamento.AdicionarQuebraDeRegra("Não foi possível cancelar o agendamento!");

            return agendamento;
        }

        public AgendaReuniao ObterPorID(int id)
        {
            var agenda = repository.ObterPorID(id);

            if (agenda != null) return agenda;

            agenda = new AgendaReuniao();
            agenda.AdicionarQuebraDeRegra("Agenda não encontrada!");
            return agenda;

        }

        public AgendaReuniao Inserir(AgendaReuniao agendaReuniao, UsuarioLogado usuarioLogado)
        {
            agendaReuniao.InformarSituacaoUsuarioDataCadastroHistorico(usuarioLogado.UsuarioID);

            if (!agendaReuniao.EstadoValido()) return agendaReuniao;

            ValidarExistenciaReuniao(agendaReuniao);

            if(agendaReuniao.EhValido && repository.Inserir(agendaReuniao))
                agendaReuniao.AdicionarMensagem("Reunião agendada com sucesso!",ETipoMensagem.SUCESSO);
            else
                agendaReuniao.AdicionarQuebraDeRegra("Não foi possível agendar a reunião!");


            return agendaReuniao;
        }

        public AgendaReuniao Editar(AgendaReuniao agendaReuniao, UsuarioLogado usuarioLogado)
        {
            var agendamentoBD = ObterPorID(agendaReuniao.AgendaReuniaoID);

            if (!agendamentoBD.EhValido) return agendamentoBD;

            agendamentoBD.Editar(agendaReuniao,usuarioLogado.UsuarioID);

            ValidarExistenciaReuniao(agendamentoBD);

            if (!agendamentoBD.EstadoValido()) return agendamentoBD;

            if (repository.Atualizar(agendamentoBD))
                agendamentoBD.AdicionarMensagem("Agendamento alterado com sucesso!", ETipoMensagem.SUCESSO);
            else
                agendamentoBD.AdicionarQuebraDeRegra("Não foi possível editar o agendamento!");

            return agendamentoBD;
        }

        private void ValidarExistenciaReuniao(AgendaReuniao agendaReuniao)
        {
            if (repository.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(agendaReuniao.AgendaReuniaoID, agendaReuniao.DataHoraInicio, agendaReuniao.DataHoraPrevisaoFim, EFinalidadeReuniao.Plenária,null))
                agendaReuniao.AdicionarQuebraDeRegra($"Já existe um agendamento para reunião {EFinalidadeReuniao.Plenária.Descricao()} neste período {agendaReuniao.DataHoraInicio} a {agendaReuniao.DataHoraPrevisaoFim}!");

            if (repository.ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(agendaReuniao.AgendaReuniaoID, agendaReuniao.DataHoraInicio,agendaReuniao.DataHoraPrevisaoFim, agendaReuniao.FinalidadeValorID, agendaReuniao.AreaID))
                agendaReuniao.AdicionarQuebraDeRegra($"Já existe um agendamento para reunião {agendaReuniao.FinalidadeValorID.Descricao()} neste período {agendaReuniao.DataHoraInicio} a {agendaReuniao.DataHoraPrevisaoFim}!");

            if(!string.IsNullOrEmpty(agendaReuniao.Numero) && repository.NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(agendaReuniao.AgendaReuniaoID,agendaReuniao.Numero,agendaReuniao.Exercicio?? 0,agendaReuniao.FinalidadeValorID,agendaReuniao.AreaID,agendaReuniao.TipoReuniaoValorID))
                agendaReuniao.AdicionarQuebraDeRegra($"Já existe um agendamento para reunião {agendaReuniao.FinalidadeValorID.Descricao()} utilizando o nº {agendaReuniao.Numero}/{agendaReuniao.Exercicio}!");
        }
    }
}
