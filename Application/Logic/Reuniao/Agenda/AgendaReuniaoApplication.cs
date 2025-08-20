namespace Application.Logic.Reuniao.Agenda
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Agenda;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Agenda;
    using global::AutoMapper;
    using Interfaces.Modules.Reuniao.Agenda;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Reuniao.Agenda;
    using ViewModel.Reuniao.Agenda.Visualizar;

    public class AgendaReuniaoApplication : BaseApplication<AgendaReuniao>, IAgendaReuniaoApplication
    {
        private readonly IAgendaReuniaoService _service;
        private readonly IAgendaReuniaoRepository _repository;

        public AgendaReuniaoApplication(IAgendaReuniaoService service, IAgendaReuniaoRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public AgendaReuniaoViewModel Inserir(AgendaReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<AgendaReuniao>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public AgendaReuniaoViewModel ObterParaEditar(int id)
        {
            return Mapper.Map<AgendaReuniaoViewModel>(_service.ObterPorID(id));
        }

        public AgendaReuniaoViewModel Editar(AgendaReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Editar(Mapper.Map<AgendaReuniao>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public AgendaReuniaoViewModel Cancelar(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(id, usuarioLogado);
            var viewModel = new AgendaReuniaoViewModel { EhValido = Entidade.EhValido };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarAgendaReuniaoViewModel ObterParaVisualizar(int id)
        {
            return Mapper.Map<VisualizarAgendaReuniaoViewModel>(_service.ObterPorID(id));
        }

        public IList<SelectListItem> ObterAgendasValidasPorTipoParticipacao(ETipoParticipacao tipoParticipacao)
        {
            EFinalidadeReuniao finalidade;

            switch (tipoParticipacao)
            {
                case ETipoParticipacao.Evento:
                case ETipoParticipacao.Serviços_de_interesse_do_Sistema_CONFEA__CREA:
                    finalidade = 0;
                    break;
                case ETipoParticipacao.Sessão_plenária:
                    finalidade = EFinalidadeReuniao.Plenária;
                    break;
                case ETipoParticipacao.Câmara_especializada:
                    finalidade = EFinalidadeReuniao.Câmara_especializada;
                    break;
                case ETipoParticipacao.Comissões:
                    finalidade = EFinalidadeReuniao.Comissão;
                    break;
                case ETipoParticipacao.Diretoria:
                    finalidade = EFinalidadeReuniao.Diretoria;
                    break;
                default:
                    finalidade = 0;
                    break;
            }

            if (finalidade == 0) return null;

            var agendas = _repository.ObterAgendasValidasPorFinalidade(finalidade);
            return agendas.ToList().Select(a => new SelectListItem { Value = a.AgendaReuniaoID.ToString(), Text = a.ObterDescricao() }).ToList();
        }

        public List<SelectListItem> ObterUtilizadasEmSolicitacoesSelectListItem()
        {
            return _repository.ObterUtilizadasEmSolicitacoes().ToList().Select(x => new SelectListItem { Text = x.ObterDescricao(), Value = x.AgendaReuniaoID.ToString() }).ToList();
        }
    }
}