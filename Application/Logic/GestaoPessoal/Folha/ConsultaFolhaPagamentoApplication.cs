namespace Application.Logic.GestaoPessoal.Folha
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoPessoal;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using global::AutoMapper;
    using Interfaces.Modules.GestaoPessoal.Folha;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.GestaoPessoal.Folha;

    public class ConsultaFolhaPagamentoApplication : BasePaginacaoPredicadoApplication<ConsultaFolhaPagamentoViewModel, FolhaPagamento>, IConsultaFolhaPagamentoApplication
    {
        private readonly IFolhaPagamentoRepository _repository;

        public ConsultaFolhaPagamentoApplication(IFolhaPagamentoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaFolhaPagamentoViewModel ConsultarPaginacao(ConsultaFolhaPagamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.FolhasPagamento = Mapper.Map<IEnumerable<FolhaPagamentoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.FolhaPagamentoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public FolhaPagamentoViewModel ObterPorID(int folhaPagamentoID)
        {
            return Mapper.Map<FolhaPagamentoViewModel>(_repository.ObterPorID(folhaPagamentoID));
        }

        protected override void PrepararParametrosDaConsulta(ConsultaFolhaPagamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel.Codigo != null)
                Predicado = Predicado.And(x => x.Codigo == viewModel.Codigo);

            if (viewModel.SituacaoValorID != null)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.DataInicial != null)
                Predicado = Predicado.And(x => x.DataCadastro >= viewModel.DataInicial);

            if (viewModel.DataFinal != null)
            {
                var dataFinal = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(x => x.DataCadastro < dataFinal);
            }
        }
    }
}