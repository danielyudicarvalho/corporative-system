namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using Application.ViewModel.Administracao;
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.Cadastro.Valor;
    using Application.ViewModel.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ColaboradorController
    {
        private JsonResult EnquadramentoFuncionalExigeInfoConselho(int cargoID)
        {
            if (!UsuarioEstaLogado) return Json(new { Exige = false, TiposConselho = Enumerable.Empty<Select2>() }, JsonRequestBehavior.AllowGet);

            var enquadramentoFuncionalExigeInfoConselho = _colaboradorApp.EnquadramentoFuncionalExigeInfoConselho(cargoID);
            return Json(new { Exige = enquadramentoFuncionalExigeInfoConselho.Key, TiposConselho = enquadramentoFuncionalExigeInfoConselho.Value }, JsonRequestBehavior.AllowGet);
        }
        private JsonResult Select2QueryColaborador(Select2Query param)
        {
            return Json(_pessoaFisicaApp.ObterPorCpfOuNomeSelect2(param, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }
        private JsonResult Select2QueryLotacao(Select2Query param)
        {
            return Json(_areaApp.ObterAreasAtivasSelect2Query(param, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }
        private JsonResult Select2QueryEnquadramentoFuncional(Select2Query param)
        {
            return Json(_cargoApp.ObterAtivosPorNomeSelect2(param, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }
        private ActionResult InserirLotacao(InserirColaboradorAreaLotacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Lotacoes = viewModel.AdicionarLotacao(Lotacoes, _areaApp.ObterAreaPorID(viewModel.AreaID ?? 0)?.DescricaoComSigla,_cargoApp.ObterCargoPorID(viewModel.CargoLotacaoID ??0)?.Nome);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/GestaoPessoal/Colaborador/EditarOuInserir/_Lotacoes.cshtml", Lotacoes);
        }
        private ActionResult RemoverLotacao(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new InserirColaboradorAreaLotacaoViewModel { ID = id };
            Lotacoes = viewModel.RemoverLotacao(Lotacoes);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/GestaoPessoal/Colaborador/EditarOuInserir/_Lotacoes.cshtml", Lotacoes);
        }
        private ActionResult InserirRamalLotacao(InserirColaboradorAreaLotacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Lotacoes = viewModel.AdicionarRamal(Lotacoes);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/GestaoPessoal/Colaborador/EditarOuInserir/_Lotacoes.cshtml", Lotacoes);
        }
        private ActionResult RemoverRamalLotacao(Guid id, int ramal)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new InserirColaboradorAreaLotacaoViewModel { ID = id, Ramal = ramal };
            Lotacoes = viewModel.RemoverRamal(Lotacoes);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/GestaoPessoal/Colaborador/EditarOuInserir/_Lotacoes.cshtml", Lotacoes);
        }
        private List<InserirColaboradorAreaLotacaoViewModel> Lotacoes
        {
            get
            {
                var lista = Session["LotacoesColaborador"] as List<InserirColaboradorAreaLotacaoViewModel>;
                if (lista != null) return lista;

                lista = new List<InserirColaboradorAreaLotacaoViewModel>();
                Session["LotacoesColaborador"] = lista;
                return lista;
            }
            set { Session["LotacoesColaborador"] = value; }
        }
        private EditarOuInserirColaboradorViewModel ConfigurarEditarOuInserViewModel(EditarOuInserirColaboradorViewModel viewModel)
        {
            if (viewModel.PessoaFisicaID.HasValue)
                viewModel.PessoasFisicas = new List<PessoaFisicaViewModel> { _pessoaFisicaApp.ObterPorID(viewModel.PessoaFisicaID.Value) };

            if (!viewModel.CargoID.HasValue) return viewModel;

            viewModel.Cargos = new List<CargoViewModel> { _cargoApp.ObterCargoPorID(viewModel.CargoID.Value) };
            var enquadramentoFuncionalExigeInfoConselho = _colaboradorApp.EnquadramentoFuncionalExigeInfoConselho(viewModel.CargoID.Value);
            viewModel.EnquadramentoFuncionalExigeInfoConselho = enquadramentoFuncionalExigeInfoConselho.Key;
            viewModel.TiposConselho = enquadramentoFuncionalExigeInfoConselho.Value.Select(x => new ValorViewModel { ValorID = (int)x.id, Descricao = x.text.ToString() });
            return viewModel;
        }
    }
}