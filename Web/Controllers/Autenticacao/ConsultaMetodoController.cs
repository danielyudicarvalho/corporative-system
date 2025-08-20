namespace MVC.Controllers.Autenticacao
{
    using Application.ViewModel.Autenticacao.Metodo;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.Entities.Autenticacao;
    using System.Web.Mvc;

    [Authorize]
    public partial class MetodoController
    {
        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaMetodoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller), Modulos = _business.ObterModulos() };
            return View("~/Views/Autenticacao/Metodo/Manutencao/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", _controller)]
        public ActionResult PesquisarMetodoMnt(PesquisaMetodoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Autenticacao/Metodo/Manutencao/_ResultadoPesquisaMetodoMnt.cshtml", Pesquisa(viewModel));
        }

        [PermissaoAcesso("AtribuirAlias", _controller)]
        public ActionResult CarregarModalAtribuirAlias(AtribuirAliasMetodoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Autenticacao/Metodo/Manutencao/_ModalAtribuirAlias.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("AtribuirAlias", _controller)]
        public ActionResult AtribuirAlias(AtribuirAliasMetodoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _metodoApp.AtribuirAlias(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Autenticacao/Metodo/Manutencao/_ResultadoPesquisaMetodoMnt.cshtml", Pesquisa(viewModel));
        }

        private PesquisaMetodoViewModel Pesquisa(PesquisaMetodoViewModel viewModel)
        {
            _business.Entidade = Mapper.Map<Metodo>(viewModel);
            _business.PaginaAtual = viewModel.PaginaAtual;
            _business.ConsultarPaginacao();
            viewModel.QtdItens = _business.QtdtItens;
            viewModel.QtdPaginas = _business.QtdPaginas;
            viewModel.Metodos = _business.Metodos;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
    }
}