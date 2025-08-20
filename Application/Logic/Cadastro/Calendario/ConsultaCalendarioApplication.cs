namespace Application.Logic.Cadastro.Calendario
{
    using global::AutoMapper;
    using System.Collections.Generic;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.Calendario;
    using Application.ViewModel.Cadastro.Calendario.Manutencao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using LinqKit;
    public class ConsultaCalendarioApplication : BasePaginacaoPredicadoApplication<ConsultaCalendarioViewModel,Domain.Logic.Entities.Cadastro.Calendario.Calendario>, IConsultaCalendarioApplication
    {

        private readonly ICalendarioRepository repository;

        public ConsultaCalendarioApplication(ICalendarioRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaCalendarioViewModel ConsultarPaginacao(ConsultaCalendarioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Calendarios = Mapper.Map<List<ResultadoConsultaCalendarioViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.CalendarioID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaCalendarioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.TipoCalendarioValorID.HasValue)
                Predicado = Predicado.And(ap => ap.TipoCalendarioValorID == viewModel.TipoCalendarioValorID);

            if (!string.IsNullOrEmpty(viewModel.Descricao))
                Predicado = Predicado.And(ap => ap.Descricao.Contains(viewModel.Descricao));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(ap => ap.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(ap => ap.DataInicio >= viewModel.DataInicio);

            if (viewModel.DataFim.HasValue)
            {
                var dataFim = viewModel.DataFim.Value.AddDays(1);
                Predicado = Predicado.And(ap => ap.DataFim < dataFim);
            }
        }
    }
}
