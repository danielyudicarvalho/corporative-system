namespace Application.Logic.Administracao.Servico
{
    using global::AutoMapper;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using LinqKit;
    using Architecture;
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.ViewModel.Administracao.Servico;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;

    using Domain.Logic.Entities.Administracao;
    public class ConsultaServicoApplication : BasePaginacaoPredicadoApplication<PesquisaServicoViewModel,Servico>, IConsultaServicoApplication
    {
        private readonly IServicoRepository repository;

        public ConsultaServicoApplication(IServicoRepository repository)
        {
            this.repository = repository;
        }

        public new PesquisaServicoViewModel ConsultarPaginacao(PesquisaServicoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Servicos = Mapper.Map<List<ResultadoPesquisaServicoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.Descricao, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(PesquisaServicoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;


            if (!string.IsNullOrEmpty(viewModel.Descricao))
                Predicado = Predicado.And(a => a.Descricao.Contains(viewModel.Descricao));

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(a => a.AreaID == viewModel.AreaID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(a => a.SituacaoValorID == (ESituacao)viewModel.SituacaoValorID);

            if (viewModel.EhTarefa.HasValue)
                Predicado = Predicado.And(a => a.EhTarefa ==  (viewModel.EhTarefa == EBoleano.SIM));
        }
    }
}
