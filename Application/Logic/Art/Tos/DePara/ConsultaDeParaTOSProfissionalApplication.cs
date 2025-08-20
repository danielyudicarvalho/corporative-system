namespace Application.Logic.Art.Tos.DePara
{
    using System.Linq;
    using LinqKit;
    using System.Collections.Generic;
    using global::AutoMapper;
    using Architecture;
    using Application.Interfaces.Modules.Art.Tos.DePara;
    using Application.ViewModel.Art.TOS.DePara;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    public class ConsultaDeParaTOSProfissionalApplication : BasePaginacaoPredicadoApplication<ConsultaDeParaTOSProfissionalViewModel, TipoObraServicoArt>, IConsultaDeParaTOSProfissionalApplication
    {
        private readonly ITipoObraServicoArtRepository repository;
        public ConsultaDeParaTOSProfissionalApplication(ITipoObraServicoArtRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaDeParaTOSProfissionalViewModel ConsultarPaginacao(ConsultaDeParaTOSProfissionalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.TiposObraServicoArts = Mapper.Map<List<ResultadoConsultaDeParaTOSProfissionalViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.Descricao, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDeParaTOSProfissionalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = p => true;

            Predicado = Predicado.And(p => (p.AtividadesTecnicasArt.Any() || p.AtividadesTecnicasArtComplemento.Any())  && p.CONFEAID == null);

            if (!string.IsNullOrWhiteSpace(viewModel.Pesquisa))
                Predicado = Predicado.And(p =>
                p.Descricao.Contains(viewModel.Pesquisa) || (p.TipoObraServicoArtFilhos.Any() &&
                p.TipoObraServicoArtFilhos.Any(x => x.Descricao.Contains(viewModel.Pesquisa) || x.NovoTipoObraServicoArtID.HasValue && x.NovoTipoObraServicoArt.Descricao.Contains(viewModel.Pesquisa))) ||
                p.GrupoArt.Descricao.Contains(viewModel.Pesquisa) ||
                p.GrupoArt.GrupoArtPai.Descricao.Contains(viewModel.Pesquisa)
                || (p.NovoTipoObraServicoArtID.HasValue &&
                    p.NovoTipoObraServicoArt.Descricao.Contains(viewModel.Pesquisa) || (p.NovoTipoObraServicoArt.TipoObraServicoArtFilhos.Any() &&
                    p.NovoTipoObraServicoArt.TipoObraServicoArtFilhos.Any(x => x.Descricao.Contains(viewModel.Pesquisa))) ||
                    p.NovoTipoObraServicoArt.GrupoArt.Descricao.Contains(viewModel.Pesquisa) ||
                    p.NovoTipoObraServicoArt.GrupoArt.GrupoArtPai.Descricao.Contains(viewModel.Pesquisa))
                );

        }
    }
}
