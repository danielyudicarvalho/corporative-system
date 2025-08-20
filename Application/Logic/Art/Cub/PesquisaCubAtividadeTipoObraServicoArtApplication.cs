namespace Application.Logic.Art.Cub
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art.Cub;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Cub;
    using global::AutoMapper;
    using Interfaces.Modules.Art.Cub;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Art.Cub;

    public class PesquisaCubAtividadeTipoObraServicoArtApplication : BasePaginacaoPredicadoApplication<PesquisaCubAtividadeTipoObraServicoArtViewModel, CubAtividadeTipoObraServicoArt>, IPesquisaCubAtividadeTipoObraServicoArtApplication
    {
        private readonly ICubAtividadeTipoObraServicoArtRepository _repository;

        public PesquisaCubAtividadeTipoObraServicoArtApplication(ICubAtividadeTipoObraServicoArtRepository repository)
        {
            _repository = repository;
        }

        public new PesquisaCubAtividadeTipoObraServicoArtViewModel ConsultarPaginacao(PesquisaCubAtividadeTipoObraServicoArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Lista = Mapper.Map<List<CubAtividadeTipoObraServicoArtViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.AtividadeArtID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(PesquisaCubAtividadeTipoObraServicoArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = p => true;

            Predicado = Predicado.And(p => p.SituacaoValorID == ESituacaoCubAtividadeTipoObraServicoArt.ATIVO);

            if (viewModel.AtividadeArtID.HasValue)
                Predicado = Predicado.And(a => a.AtividadeArtID == viewModel.AtividadeArtID.Value);

            if (viewModel.TipoObraServicoArtID.HasValue)
                Predicado = Predicado.And(a => a.TipoObraServicoArtID == viewModel.TipoObraServicoArtID.Value || a.TipoObraServicoComplementoArtID == viewModel.TipoObraServicoArtID);
        }
    }
}