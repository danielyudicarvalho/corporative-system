namespace Application.Interfaces.Modules.Reuniao.Agenda
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Reuniao.Agenda;
    using ViewModel.Reuniao.Agenda.Visualizar;

    public interface IAgendaReuniaoApplication : IBaseApplication<AgendaReuniao>
    {
        AgendaReuniaoViewModel Inserir(AgendaReuniaoViewModel viewModel, UsuarioLogado usuarioLogado);
        AgendaReuniaoViewModel ObterParaEditar(int id);
        AgendaReuniaoViewModel Editar(AgendaReuniaoViewModel viewModel, UsuarioLogado usuarioLogado);
        AgendaReuniaoViewModel Cancelar(int id, UsuarioLogado usuarioLogado);
        VisualizarAgendaReuniaoViewModel ObterParaVisualizar(int id);
        IList<SelectListItem> ObterAgendasValidasPorTipoParticipacao(ETipoParticipacao tipoParticipacao);
        List<SelectListItem> ObterUtilizadasEmSolicitacoesSelectListItem();
    }
}