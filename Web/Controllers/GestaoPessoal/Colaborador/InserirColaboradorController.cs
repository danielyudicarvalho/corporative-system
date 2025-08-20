namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Application.ViewModel.GestaoPessoal.Colaborador;
    using Architecture;
    using Domain.Logic.Entities;
    using System;
    using System.Web.Mvc;
    public partial class ColaboradorController
    {
        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Lotacoes = null;
            return View("~/Views/GestaoPessoal/Colaborador/Inserir.cshtml", new EditarOuInserirColaboradorViewModel { Efetivo = true });
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir(EditarOuInserirColaboradorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Lotacoes = Lotacoes;
            viewModel = _colaboradorApp.Inserir(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido)
            {
                Lotacoes = null;
                return RedirectToAction("Index");
            }

            viewModel = ConfigurarEditarOuInserViewModel(viewModel);
            return View("~/Views/GestaoPessoal/Colaborador/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public PartialViewResult ObrterLotacaoPessoaFisica(int id)
        {
            var viewModel = _pessoaFisicaApp.ObterParaVisualizar(id);
            if (viewModel == null || !viewModel.PessoasAreasValidas.Any())
            {
                Lotacoes = null;
                return null;
            }

            Lotacoes = Mapper.Map<List<InserirColaboradorAreaLotacaoViewModel>>(viewModel.PessoasAreasValidas);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/GestaoPessoal/Colaborador/EditarOuInserir/_Lotacoes.cshtml", Lotacoes);

        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult EnquadramentoFuncionalExigeInfoConselhoInserir(int cargoID)
        {
            return EnquadramentoFuncionalExigeInfoConselho(cargoID);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult Select2QueryCargos(Select2Query param)
        {
            return Json(_cargoApp.ObterAtivosPorNomeSelect2(param,UsuarioLogado.UsuarioID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult Select2QueryColaboradorInserir(Select2Query param)
        {
            return Select2QueryColaborador(param);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult Select2QueryLotacaoInserir(Select2Query param)
        {
            return Select2QueryLotacao(param);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult Select2QueryEnquadramentoFuncionalInserir(Select2Query param)
        {
            return Select2QueryEnquadramentoFuncional(param);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult InserirLotacaoInserir(InserirColaboradorAreaLotacaoViewModel viewModel)
        {
            return InserirLotacao(viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult RemoverLotacaoInserir(Guid id)
        {
            return RemoverLotacao(id);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult InserirRamalLotacaoInserir(InserirColaboradorAreaLotacaoViewModel viewModel)
        {
            return InserirRamalLotacao(viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult RemoverRamalLotacaoInserir(Guid id, int ramal)
        {
            return RemoverRamalLotacao(id, ramal);
        }
    }
}