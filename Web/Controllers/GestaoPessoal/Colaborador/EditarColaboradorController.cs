namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using Application.ViewModel.GestaoPessoal.Colaborador;
    using Architecture;
    using Domain.Logic.Entities;
    using System;
    using System.Web.Mvc;

    public partial class ColaboradorController
    {
        [PermissaoAcesso("Editar", _controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _colaboradorApp.ObterParaEditar(id);
            if (viewModel.EhValido)
            {
                viewModel.EhEdicao = true;
                Lotacoes = viewModel.Lotacoes;
                return View("~/Views/GestaoPessoal/Colaborador/Editar.cshtml", ConfigurarEditarOuInserViewModel(viewModel));
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Editar", _controller)]
        public ActionResult Editar(EditarOuInserirColaboradorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Lotacoes = Lotacoes;
            viewModel = _colaboradorApp.Editar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido)
            {
                Lotacoes = null;
                return RedirectToAction("Visualizar", new {id = viewModel.ColaboradorID});
            }

            viewModel = ConfigurarEditarOuInserViewModel(viewModel);
            viewModel.EhEdicao = true;
            return View("~/Views/GestaoPessoal/Colaborador/Editar.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", _controller)]
        public ActionResult CarregarEnqudramentoEditar()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/GestaoPessoal/Colaborador/EditarOuInserir/_Enquadramento.cshtml", new EditarOuInserirColaboradorViewModel());
        }

        [PermissaoAcesso("Editar", _controller)]
        public JsonResult EnquadramentoFuncionalExigeInfoConselhoEditar(int cargoID)
        {
            return EnquadramentoFuncionalExigeInfoConselho(cargoID);
        }

        [PermissaoAcesso("Editar", _controller)]
        public JsonResult Select2QueryColaboradorEditar(Select2Query param)
        {
            return Select2QueryColaborador(param);
        }

        [PermissaoAcesso("Editar", _controller)]
        public JsonResult Select2QueryLotacaoEditar(Select2Query param)
        {
            return Select2QueryLotacao(param);
        }

        [PermissaoAcesso("Editar", _controller)]
        public JsonResult Select2QueryEnquadramentoFuncionalEditar(Select2Query param)
        {
            return Select2QueryEnquadramentoFuncional(param);
        }

        [HttpPost, PermissaoAcesso("Editar", _controller)]
        public ActionResult InserirLotacaoEditar(InserirColaboradorAreaLotacaoViewModel viewModel)
        {
            viewModel.EhEdicao = true;
            return InserirLotacao(viewModel);
        }

        [PermissaoAcesso("Editar", _controller)]
        public ActionResult RemoverLotacaoEditar(Guid id)
        {
            return RemoverLotacao(id);
        }

        [HttpPost, PermissaoAcesso("Editar", _controller)]
        public ActionResult InserirRamalLotacaoEditar(InserirColaboradorAreaLotacaoViewModel viewModel)
        {
            return InserirRamalLotacao(viewModel);
        }

        [PermissaoAcesso("Editar", _controller)]
        public ActionResult RemoverRamalLotacaoEditar(Guid id, int ramal)
        {
            return RemoverRamalLotacao(id, ramal);
        }
    }
}