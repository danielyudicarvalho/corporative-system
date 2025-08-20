namespace Application.Logic.Art.Atividade
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art.Atividade;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Art.Atividade;
    public class ConsultaAtividadeArtApplication : BasePaginacaoPredicadoApplication<PesquisaAtividadeArtViewModel, AtividadeArt>, IConsultaAtividadeArtApplication
    {
        private readonly IAtividadeArtRepository _repository;

        public ConsultaAtividadeArtApplication(IAtividadeArtRepository repository)
        {
            _repository = repository;
        }

        public new PesquisaAtividadeArtViewModel ConsultarPaginacao(PesquisaAtividadeArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Atividades = Mapper.Map<List<AtividadeArtViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.AtividadeArtID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public IEnumerable<SelectListItem> ObterAtividadesAtivasPorTipoArt(ETipoArt tipo)
        {
            return _repository.ObterAtividadesArtPorTipo(tipo).AsEnumerable().Select(a =>
                new SelectListItem { Text = a.Descricao, Value = a.AtividadeArtID.ToString() }).ToList();
        }

        public IList<SelectListItem> ObterAtividadesUtilizadasEmArt()
        {
            return _repository.ObterAtividadesUtilizadasEmArt().ToList().Select(a =>
                new SelectListItem { Text = a.Descricao, Value = a.AtividadeArtID.ToString() }).ToList();
        }

        public IList<SelectListItem> ObterAtividadesArtPorProfissionalID(int profissionalID)
        {
            return _repository.ObterAtividadesArtPorProfissionalID(profissionalID).ToList().Select(a =>
                new SelectListItem { Text = a.Descricao, Value = a.AtividadeArtID.ToString() }).ToList();
        }

        public AtividadeArtViewModel ObterPorID(int atividadeArtID)
        {
            return Mapper.Map<AtividadeArtViewModel>(_repository.ObterPorID(atividadeArtID));
        }

        protected override void PrepararParametrosDaConsulta(PesquisaAtividadeArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (!string.IsNullOrWhiteSpace(viewModel.Descricao))
                Predicado = Predicado.And(a => a.Descricao.Contains(viewModel.Descricao));

            if (viewModel.TipoArt != null)
                Predicado = Predicado.And(a => a.TiposArt.Any(x => x.ValorID == (int)viewModel.TipoArt.Value));

            if (viewModel.GaleraCodigo != null)
                Predicado = Predicado.And(a => a.GaleraCodigo == viewModel.GaleraCodigo);

            if (viewModel.GrupoAtividadeArtID != null)
                Predicado = Predicado.And(a => a.GrupoAtividadeArtID == viewModel.GrupoAtividadeArtID);

        }
    }
}
