namespace Application.Logic.Diaria.Especie
{
    using System.Collections.Generic;
    using global::AutoMapper;
    using LinqKit;
    using Architecture;
    using Application.Interfaces.Modules.Diaria.Especie;
    using Application.ViewModel.Diaria.Especie.Manutencao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.EspeciePagamento;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    public class ConsultaDiariaEspeciePagamentoApplication : BasePaginacaoPredicadoApplication<ConsultaDiariaEspeciePagamentoViewModel,DiariaEspeciePagamento>, IConsultaDiariaEspeciePagamentoApplication
    {
        private readonly IDiariaEspeciePagamentoRepository repository;

        public ConsultaDiariaEspeciePagamentoApplication(IDiariaEspeciePagamentoRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaDiariaEspeciePagamentoViewModel ConsultarPaginacao(ConsultaDiariaEspeciePagamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.EspeciesPagamento = Mapper.Map<List<ResultadoConsultaDiariaEspeciePagamentoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DiariaEspeciePagamentoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDiariaEspeciePagamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.TipoBeneficiarioValorID.HasValue)
                Predicado = Predicado.And(ap => ap.TipoBeneficiarioValorID == viewModel.TipoBeneficiarioValorID);

            if (viewModel.EspecieValorID.HasValue)
                Predicado = Predicado.And(ap => ap.EspecieValorID == viewModel.EspecieValorID);

            if (viewModel.Exercicio.HasValue)
                Predicado = Predicado.And(ap => ap.Exercicio == viewModel.Exercicio);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(ap => ap.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}
