namespace Application.Logic.Cadastro.Judicial
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Judicial;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Judicial;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Judicial;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Judicial;

    public class ConsultaOrgaoJulgadorApplication : BasePaginacaoPredicadoApplication<ConsultaOrgaoJulgadorViewModel, OrgaoJulgador>, IConsultaOrgaoJulgadorApplication
    {
        private readonly IOrgaoJulgadorRepository _repository;

        public ConsultaOrgaoJulgadorApplication(IOrgaoJulgadorRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaOrgaoJulgadorViewModel ConsultarPaginacao(ConsultaOrgaoJulgadorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Orgaos = Mapper.Map<List<VisualizarOrgaoJulgadorViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.Descricao, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaOrgaoJulgadorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (!string.IsNullOrWhiteSpace(viewModel.Descricao))
                Predicado = Predicado.And(x => x.Descricao.ToLower().Contains(viewModel.Descricao.ToLower()));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}