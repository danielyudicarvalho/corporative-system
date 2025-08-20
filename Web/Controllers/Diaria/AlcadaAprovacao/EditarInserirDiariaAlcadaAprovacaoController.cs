namespace MVC.Controllers.Diaria.AlcadaAprovacao
{
    using Application.ViewModel.Diaria.AlcadaAprovacao.EditarInserir;
    using Architecture;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public partial class DiariaAlcadaAprovacaoController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/AlcadaAprovacao/EditarInserir/Inserir.cshtml", ConfigurarParaEditarInserir(new EditarInserirDiariaAlcadaAprovacaoViewModel()));
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(EditarInserirDiariaAlcadaAprovacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Aprovadores = Aprovadores;
            viewModel = _alcadaAprovacaoApp.Inserir(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Diaria/AlcadaAprovacao/EditarInserir/Inserir.cshtml", ConfigurarParaEditarInserir(viewModel));

            Aprovadores = null;
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _alcadaAprovacaoApp.ObterParaEditar(id);
            if (viewModel.EhValido) return View("~/Views/Diaria/AlcadaAprovacao/EditarInserir/Editar.cshtml", ConfigurarParaEditarInserir(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(EditarInserirDiariaAlcadaAprovacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Aprovadores = Aprovadores;
            viewModel = _alcadaAprovacaoApp.Editar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Diaria/AlcadaAprovacao/EditarInserir/Editar.cshtml", ConfigurarParaEditarInserir(viewModel));

            Aprovadores = null;
            return RedirectToAction("Visualizar", new { id = viewModel.DiariaAlcadaAprovacaoID });
        }

        [Authorize]
        public JsonResult ObterCargosPorAreaSelect2(int areaID)
        {
            return Json(_cargoApp.ObterCargosAtivosPorAreaSelect2(areaID), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult AdicionarAprovador(AdicionarDiariaAlcadaAprovacaoAprovadorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelAlcadaAprovacao = new EditarInserirDiariaAlcadaAprovacaoViewModel { Aprovadores = Aprovadores };
            var aprovador = new EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel
            {
                Ordem = viewModel.Ordem ?? 0,
                CargoID = viewModel.CargoID ?? 0,
                AreaID = viewModel.AreaID ?? 0,
                Cargo = _cargoApp.ObterCargoPorID(viewModel.CargoID ?? 0)?.Nome,
                Area = _areaApp.ObterAreaPorID(viewModel.AreaID ?? 0)?.DescricaoComSigla
            };

            viewModelAlcadaAprovacao.AdicionarAprovador(aprovador);
            if (!viewModelAlcadaAprovacao.EhValido) return AlertErro(viewModelAlcadaAprovacao.ObterMensagens());

            EmiteMensagem(viewModelAlcadaAprovacao.ObterMensagens());
            return PartialView("~/Views/Diaria/AlcadaAprovacao/EditarInserir/_Aprovadores.cshtml", viewModelAlcadaAprovacao);
        }

        [Authorize]
        public ActionResult RemoverAprovador(AdicionarDiariaAlcadaAprovacaoAprovadorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelAlcadaAprovacao = new EditarInserirDiariaAlcadaAprovacaoViewModel { Aprovadores = Aprovadores };
            var aprovador = new EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel { CargoID = viewModel.CargoID ?? 0, AreaID = viewModel.AreaID ?? 0 };

            viewModelAlcadaAprovacao.RemoverAprovador(aprovador);
            EmiteMensagem(viewModelAlcadaAprovacao.ObterMensagens());
            return PartialView("~/Views/Diaria/AlcadaAprovacao/EditarInserir/_Aprovadores.cshtml", viewModelAlcadaAprovacao);
        }

        private List<EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel> Aprovadores
        {
            get
            {
                var lista = Session["AprovadoresAlcadaAprovacao"] as List<EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel>;
                if (lista == null)
                {
                    lista = new List<EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel>();
                    Session["AprovadoresAlcadaAprovacao"] = lista;
                }

                return lista;
            }
            set { Session["AprovadoresAlcadaAprovacao"] = value; }
        }
        private EditarInserirDiariaAlcadaAprovacaoViewModel ConfigurarParaEditarInserir(EditarInserirDiariaAlcadaAprovacaoViewModel viewModel)
        {
            Aprovadores = viewModel.Aprovadores;
            viewModel.Areas = _areaApp.ObterAreasAtivas();
            return viewModel;
        }
    }
}