namespace MVC.Controllers.Art
{
    using Application.ViewModel.Art.Emissao.AtividadeTecnica;
    using Architecture;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public partial class ArtController
    {
        [PermissaoAcesso("Emitir", controller)]
        public ActionResult Atividade(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarAtividadeTecnica(id, UsuarioLogado);
            if (!viewModel.EhValido) return RedirectToAction("Index");

            ConfigurarAtividadeTecnicaViewModel(viewModel);
            return View("~/Views/Art/Emissao/Atividade/Atividade.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult Atividade(NovaAtividadeTecnicaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.ValidarAtividadeTecnica(viewModel.ArtID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                switch (viewModel.TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                    case ETipoArt.CARGO__FUNÇÃO:
                        return RedirectToAction("DeclaracoesEntidadeClasseLei", "Art", new { id = viewModel.ArtID });
                    case ETipoArt.MULTIPLA_MENSAL:
                        return RedirectToAction("Contratante", "ArtMultiplaMensal", new { id = viewModel.ArtID });
                }
            }

            ConfigurarAtividadeTecnicaViewModel(viewModel);
            return View("~/Views/Art/Emissao/Atividade/Atividade.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult IncluirAtividade(NovaAtividadeTecnicaArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = viewModel.AtividadeTecnicaArtID == 0 ? _emissaoArtApp.InserirAtividadeTecnica(viewModel, UsuarioLogado) : _emissaoArtApp.EditarAtividadeTecnica(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
            {
                LimparMensagens();
                return AlertErro(viewModel.ObterMensagens());
            }

            EmiteMensagem(viewModel.ObterMensagens(), true);
            viewModel = _emissaoArtApp.ObterParaInformarAtividadeTecnica(viewModel.ArtID, UsuarioLogado);
            return PartialView("~/Views/Art/Emissao/Atividade/_Atividades.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Emitir", controller)]
        public ActionResult CarregarAtividadeEdicao(int artID, int atividadeID)
        {
            if (!UsuarioEstaLogado) return null;

            var viewModel = _emissaoArtApp.ObterParaInformarAtividadeTecnica(artID, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return null;
            }

            viewModel.Editar(atividadeID);
            ConfigurarAtividadeTecnicaViewModel(viewModel);
            return PartialView("~/Views/Art/Emissao/Atividade/_FormeAtividade.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult RemoverAtividade(int id, int artID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ExcluirAtividadeTecnica(artID, id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Art/Emissao/Atividade/_Atividades.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterGrupoSubGrupoObraServicoComplementoAtividade(Select2Query param)
        {
            return Json(_tipoObraServicoArtApp.ObterGrupoSubGrupoObraServicoComplementoAtividade(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterObraServicoPorAtividadeETipoArt(int atividadeArtID, ETipoArt tipoArt)
        {
            return Json(_tipoObraServicoArtApp.ObterTodosAtivosPorAtividadeTipoArt(atividadeArtID, tipoArt), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObterAjudaAtividade(int atividadeArtID)
        {
            var viewModel = consultaAtividadeArtApp.ObterPorID(atividadeArtID);

            return Json(viewModel?.ObterAjuda(),JsonRequestBehavior.AllowGet);
        }


        protected void ConfigurarAtividadeTecnicaViewModel(NovaAtividadeTecnicaArtViewModel viewModel)
        {
            viewModel.AtividadesArt = consultaAtividadeArtApp.ObterAtividadesAtivasPorTipoArt(viewModel.TipoArtValorID);

            if (viewModel.TipoObraServicoArtID.HasValue)
            {
                var tipoObraServicoArt = _tipoObraServicoArtApp.ObterPorTipo(viewModel.TipoObraServicoArtID.Value);
                var sli = new SelectListItem
                {
                    Value = viewModel.TipoObraServicoArtID.ToString(),
                    Text = tipoObraServicoArt.DescricaoCompleta
                };
                viewModel.TiposObraServico = new List<SelectListItem> { sli };
            }

            viewModel.Niveis = nivelOperacaoArtApp.ObterTotdosAtivos();
            viewModel.UnidadesMedidasAtividadeArt = unidadeAtividadeArtApp.ObterUnidadesArtPorTipo(viewModel.TipoArtValorID);
        }
    }
}