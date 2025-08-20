namespace MVC.Controllers.SistemaLegado.Art
{
    using Application.ViewModel.SistemaLegado.Art;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ArtSistemaLegadoController
    {
        [PermissaoAcesso("Incluir", controller)]
        public ActionResult Incluir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Atividades = null;
            return View("~/Views/SistemaLegado/Art/EditarOuInserir/Inserir.cshtml", ConfigurarViewModelEditarOuInserir(new EditarInserirArtSistemaLegadoViewModel()));
        }

        [HttpPost, PermissaoAcesso("Incluir", controller)]
        public ActionResult Incluir(EditarInserirArtSistemaLegadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Atividades = Atividades;
            viewModel = _artSistemaLegadoApp.Inserir(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return View("~/Views/SistemaLegado/Art/EditarOuInserir/Inserir.cshtml", ConfigurarViewModelEditarOuInserir(viewModel));

            Atividades = null;
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(long id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Atividades = null;
            var viewModel = _artSistemaLegadoApp.ObterParaEditar(id);
            if (viewModel.EhValido) return View("~/Views/SistemaLegado/Art/EditarOuInserir/Editar.cshtml", ConfigurarViewModelEditarOuInserir(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(EditarInserirArtSistemaLegadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Atividades = Atividades;
            viewModel = _artSistemaLegadoApp.Alterar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return View("~/Views/SistemaLegado/Art/EditarOuInserir/Editar.cshtml", ConfigurarViewModelEditarOuInserir(viewModel));

            Atividades = null;
            return RedirectToAction("Index");
        }

        [Authorize]
        public JsonResult ObterMunicipiosPorUF(EUF uf)
        {
            return Json(!UsuarioEstaLogado ? Enumerable.Empty<Select2>() : _artCidadeSistemaLegadoApp.ObterMunicipiosSelect2PorUF(uf), JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        public JsonResult ObterDadosProfissionalPorCpf(string cpf)
        {
            if (!UsuarioEstaLogado || string.IsNullOrWhiteSpace(cpf.RemoveMascara())) return Json(string.Empty, JsonRequestBehavior.AllowGet);

            var profissional = _profissionalSistemaLegadoApp.ObterPorCpf(cpf);
            return profissional == null ? Json(string.Empty, JsonRequestBehavior.AllowGet) :
                Json(new
                {
                    ProfissionalID = profissional.ProfissionalPocoID,
                    Descricao = $"{profissional.NumeroRegistro ?? profissional.NumeroVisto}{profissional.TipoProfissional} - {profissional.Nome}",
                    Titulos = profissional.Titulos.OrderBy(t => t.Titulo.Descricao).ToList().Select(t => new Select2(t.Titulo.Codigo, $"{t.Titulo.Codigo} - {t.Titulo.Descricao}"))
                }, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        public JsonResult ObterDadosEmpresaPorCnpj(string cnpj)
        {
            if (!UsuarioEstaLogado || string.IsNullOrWhiteSpace(cnpj.RemoveMascara())) return Json(string.Empty, JsonRequestBehavior.AllowGet);

            var empresa = _empresaSistemaLegadoApp.ObterPorCnpj(cnpj);
            return empresa == null ?
                Json(string.Empty, JsonRequestBehavior.AllowGet) :
                Json(new { EmpresaID = empresa.EmpresaPocoID, Descricao = $"{empresa.NumeroRegistro ?? empresa.NumeroVisto} - {empresa.RazaoSocial ?? empresa.NomeFantasia}" }, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        public ActionResult CarregarModalAdicionarAtividadeTecnica()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/SistemaLegado/Art/EditarOuInserir/_FormModalAdicionarAtividadeTecnica.cshtml", new EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel
            {
                Unidades = _artSistemaLegadoApp.ObterUnidadeMedidasSelectListItem(),
                Niveis = _artSistemaLegadoApp.ObterNiveisSelectListItem(),
                Classificacoes = _artSistemaLegadoApp.ObterClassificacoesSelectListItem(),
                Atividades = _artSistemaLegadoApp.ObterAtividadesSelectListItem()
            });
        }

        [HttpPost, Authorize]
        public ActionResult AdicionarAtividadeTecnica(EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelArt = new EditarInserirArtSistemaLegadoViewModel { Atividades = Atividades };
            viewModelArt.AdicionarAtividadeTecnica(viewModel);

            if (!viewModelArt.EhValido) return AlertErro(viewModelArt.ObterMensagens());

            EmiteMensagem(viewModelArt.ObterMensagens());
            return PartialView("~/Views/SistemaLegado/Art/EditarOuInserir/_Atividades.cshtml", viewModelArt.Atividades);
        }

        [Authorize]
        public ActionResult RemoverAtividadeTecnica(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new EditarInserirArtSistemaLegadoViewModel { Atividades = Atividades };
            viewModel.RemoverAtividadeTecnica(id);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/SistemaLegado/Art/EditarOuInserir/_Atividades.cshtml", viewModel.Atividades);
        }

        private EditarInserirArtSistemaLegadoViewModel ConfigurarViewModelEditarOuInserir(EditarInserirArtSistemaLegadoViewModel viewModel)
        {
            if (viewModel.UfContratante.HasValue)
                viewModel.CidadesContratante = _artCidadeSistemaLegadoApp.ObterMunicipiosSelectListItemPorUF(viewModel.UfContratante.Value);

            if (viewModel.UfEnderecoObra.HasValue)
                viewModel.CidadesEnderecoObra = _artCidadeSistemaLegadoApp.ObterMunicipiosSelectListItemPorUF(viewModel.UfEnderecoObra.Value);

            viewModel.Entidades = _artEntidadeSistemaLegadoApp.ObterEntidadesSelectList();
            Atividades = viewModel.Atividades;
            return viewModel;
        }
        private List<EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel> Atividades
        {
            get
            {
                var lista = Session["AtividadesTecnicasArtSistemaLegado"] as List<EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel>;
                if (lista == null)
                {
                    lista = new List<EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel>();
                    Session["AtividadesTecnicasArtSistemaLegado"] = lista;
                }

                return lista;
            }
            set { Session["AtividadesTecnicasArtSistemaLegado"] = value; }
        }
    }
}