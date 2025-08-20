namespace Application.Logic.GestaoDocumento
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using global::AutoMapper;
    using Interfaces.Modules.GestaoDocumento;
    using LinqKit;
    using System.Collections.Generic;
    using System.Data.Entity;
    using ViewModel.GestaoDocumento.Manutencao;

    public class ConsultaGeDocApplication : BasePaginacaoPredicadoApplication<ConsultaGeDocViewModel, GeDoc>, IConsultaGeDocApplication
    {
        private readonly IGeDocRepository repository;

        public ConsultaGeDocApplication(IGeDocRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaGeDocViewModel ConsultarPaginacao(ConsultaGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Docs = Mapper.Map<List<ResultadoConsultaGeDocViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.GeDocID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(d => d.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(d => d.AreaID == viewModel.AreaID);

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(d => d.ServicoID == viewModel.ServicoID);

            if (viewModel.Versao.HasValue)
                Predicado = Predicado.And(d => d.Versao == viewModel.Versao);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(d => d.DataProximaRevisao.HasValue && DbFunctions.TruncateTime(d.DataProximaRevisao).Value >= viewModel.DataInicio);

            if (viewModel.DataFim.HasValue)
                Predicado = Predicado.And(d => d.DataProximaRevisao.HasValue && DbFunctions.TruncateTime(d.DataProximaRevisao).Value <= viewModel.DataFim);

            if (!string.IsNullOrWhiteSpace(viewModel.Descricao))
                Predicado = Predicado.And(d => d.Descricao.Contains(viewModel.Descricao));
        }
    }
}