namespace Application.Logic.Reuniao.Agenda
{
    using System.Collections.Generic;
    using global::AutoMapper;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Agenda;
    using LinqKit;
    using Architecture;
    using Application.Interfaces.Modules.Reuniao.Agenda;
    using Application.ViewModel.Reuniao.Agenda.Manutencao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Agenda;
    public class ConsultaAgendaReuniaoApplication : BasePaginacaoPredicadoApplication<ConsultaAgendaReuniaoViewModel,AgendaReuniao>, IConsultaAgendaReuniaoApplication
    {
        private readonly IAgendaReuniaoRepository repository;

        public ConsultaAgendaReuniaoApplication(IAgendaReuniaoRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaAgendaReuniaoViewModel ConsultarPaginacao(ConsultaAgendaReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Agendas = Mapper.Map<List<ResultadoConsultaAgendaReuniaoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.AgendaReuniaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaAgendaReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.FinalidadeValorID.HasValue)
                Predicado = Predicado.And(ap => ap.FinalidadeValorID == viewModel.FinalidadeValorID);

            if (!string.IsNullOrEmpty(viewModel.Numero))
                Predicado = Predicado.And(ap => ap.Numero.Equals(viewModel.Numero));

            if (viewModel.Exercicio.HasValue)
                Predicado = Predicado.And(ap => ap.Exercicio == viewModel.Exercicio);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(ap => ap.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(ap => ap.DataHoraInicio >= viewModel.DataInicio);

            if (viewModel.DataFim.HasValue)
            {
                var dataFim = viewModel.DataFim.Value.AddDays(1);
                Predicado = Predicado.And(ap => ap.DataHoraPrevisaoFim < dataFim);
            }
        }
    }
}
