namespace Application.Logic.DividaAtiva.Livro
{
    using System.Collections.Generic;
    using global::AutoMapper;
    using Commons.Util;
    using LinqKit;
    using Architecture;
    using Application.Interfaces.Modules.DividaAtiva.Livro;
    using Application.ViewModel.DividaAtiva.Livro.Manutencao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    public class ConsultaDividaAtivaLivroApplication : BasePaginacaoPredicadoApplication<ConsultaLivroDividaAtivaViewModel, DividaAtivaLivro>, IConsultaDividaAtivaLivroApplication
    {
        private readonly IDividaAtivaLivroRepository repository;

        public ConsultaDividaAtivaLivroApplication(IDividaAtivaLivroRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaLivroDividaAtivaViewModel ConsultarPaginacao(ConsultaLivroDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Livros = Mapper.Map<List<ResultadoConsultaDividaAtivaLivroViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DividaAtivaLivroID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }


        protected override void PrepararParametrosDaConsulta(ConsultaLivroDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.Exercicio.HasValue)
                Predicado = Predicado.And(x => x.Exercicio == viewModel.Exercicio);
        }
    }
}
