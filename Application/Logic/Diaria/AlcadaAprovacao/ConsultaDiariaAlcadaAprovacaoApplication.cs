namespace Application.Logic.Diaria.AlcadaAprovacao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.AlcadaAprovacao;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Diaria.AlcadaAprovacao.Manutencao;

    public class ConsultaDiariaAlcadaAprovacaoApplication : BasePaginacaoPredicadoApplication<ConsultaDiariaAlcadaAprovacaoViewModel, DiariaAlcadaAprovacao>, IConsultaDiariaAlcadaAprovacaoApplication
    {
        private readonly IDiariaAlcadaAprovacaoRepository _repository;

        public ConsultaDiariaAlcadaAprovacaoApplication(IDiariaAlcadaAprovacaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDiariaAlcadaAprovacaoViewModel ConsultarPaginacao(ConsultaDiariaAlcadaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Alcadas = Mapper.Map<List<ResultadoConsultaDiariaAlcadaAprovacaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DiariaAlcadaAprovacaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDiariaAlcadaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(ap => ap.AreaID == viewModel.AreaID);

            if (viewModel.TipoParticipacaoValorID.HasValue)
                Predicado = Predicado.And(ap => ap.TipoParticipacaoValorID == viewModel.TipoParticipacaoValorID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(ap => ap.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}