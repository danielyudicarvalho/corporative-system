namespace Application.Logic.Administracao.Area
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::AutoMapper;
    using Interfaces.Modules.Administracao.Area;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Administracao.Area.Manutencao;
    using Domain.Logic.Entities.Administracao;

    public class ConsultaAreaApplication : BasePaginacaoPredicadoApplication<ConsultaAreaViewModel,Area>, IConsultaAreaApplication
    {
        private readonly IAreaRepository _repository;

        public ConsultaAreaApplication(IAreaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaAreaViewModel ConsultarPaginacao(ConsultaAreaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Areas = Mapper.Map<IEnumerable<ResultadoConsultaAreaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.Descricao, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaAreaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (!string.IsNullOrEmpty(viewModel.Sigla))
                Predicado = Predicado.And(a => a.Sigla.Contains(viewModel.Sigla));

            if (!string.IsNullOrEmpty(viewModel.Descricao))
                Predicado = Predicado.And(a => a.Descricao.Contains(viewModel.Descricao));

            if (!string.IsNullOrEmpty(viewModel.Email))
                Predicado = Predicado.And(a => a.Email.Contains(viewModel.Email));

            if (viewModel.MunicipioID.HasValue)
                Predicado = Predicado.And(a => a.MunicipioID == viewModel.MunicipioID);

            if (viewModel.AreaPaiID.HasValue)
                Predicado = Predicado.And(a => a.AreaPaiID == viewModel.AreaPaiID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(a => a.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}