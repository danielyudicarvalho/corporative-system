namespace Application.Logic.Art.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Art;
    using ViewModel.Art.Visualizar;

    public class ConsultaPublicaArtApplication : BasePaginacaoPredicadoApplication<ConsultaPublicaArtViewModel, Art>, IConsultaPublicaArtApplication
    {
        private readonly IArtRepository _repository;

        public ConsultaPublicaArtApplication(IArtRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaPublicaArtViewModel ConsultarPaginacao(ConsultaPublicaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Arts = Mapper.Map<List<VisualizarArtViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, a => a.Numero, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaPublicaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = p => true;
            Predicado = Predicado.And(a => new[] { ESituacaoART.SUBSTITUÍDA, ESituacaoART.BAIXADA, ESituacaoART.ATIVA }.Contains(a.SituacaoValorID));

            if (!string.IsNullOrWhiteSpace(viewModel.Numero))
                Predicado = Predicado.And(a => a.Numero == viewModel.Numero);

            viewModel.CpfCnpjContratante = viewModel.CpfCnpjContratante.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjContratante))
                Predicado = Predicado.And(a => a.Contratantes.Any(c => c.CpfCnpjContratante.Contains(viewModel.CpfCnpjContratante)));
        }
    }
}