namespace Application.Logic.Cadastro.Cartorio
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Cartorio;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Cartorio;

    public class ConsultaCartorioApplication : BasePaginacaoPredicadoApplication<ConsultaCartorioViewModel, Cartorio>, IConsultaCartorioApplication
    {
        private readonly ICartorioRepository _repository;

        public ConsultaCartorioApplication(ICartorioRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaCartorioViewModel ConsultarPaginacao(ConsultaCartorioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Cartorios = Mapper.Map<List<VisualizarCartorioViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.Nome, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaCartorioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (!string.IsNullOrWhiteSpace(viewModel.Nome))
                Predicado = Predicado.And(x => x.Nome.ToLower().Contains(viewModel.Nome.ToLower()));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}
