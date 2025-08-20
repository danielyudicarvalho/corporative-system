namespace MVC.Controllers.Anuidade.Cobranca
{
    using Application.ViewModel.Anuidade.Cobranca;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class AnuidadeCobrancaController
    {
        [PermissaoAcesso("GerarNotificacaoLancamento", controller)]
        public ActionResult GerarNotificacaoLancamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _anuidadeCobrancaApp.ObterParaGerarNotificacaoLancamento(id, UsuarioLogado);
            if (viewModel.EhValido)
            {
                viewModel = ConfigurarViewModelGerarDocumentoAnuidadeCobranca(viewModel);
                return View("~/Views/Anuidade/Cobranca/Documento/GerarNotificacaoLancamento.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("GerarNotificacaoLancamento", controller)]
        public ActionResult GerarNotificacaoLancamento(GerarDocumentoAnuidadeCobrancaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _anuidadeCobrancaApp.GerarNotificacaoLancamento(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.AnuidadeCobrancaID });

            viewModel = ConfigurarViewModelGerarDocumentoAnuidadeCobranca(viewModel);
            return View("~/Views/Anuidade/Cobranca/Documento/GerarNotificacaoLancamento.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarDespachoCancelamento", controller)]
        public ActionResult GerarDespachoCancelamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _anuidadeCobrancaApp.ObterParaGerarDespachoCancelamento(id, UsuarioLogado);
            if (viewModel.EhValido)
            {
                viewModel = ConfigurarViewModelGerarDocumentoAnuidadeCobranca(viewModel);
                return View("~/Views/Anuidade/Cobranca/Documento/GerarDespachoCancelamento.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("GerarDespachoCancelamento", controller)]
        public ActionResult GerarDespachoCancelamento(GerarDocumentoAnuidadeCobrancaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _anuidadeCobrancaApp.GerarDespachoCancelamento(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.AnuidadeCobrancaID });

            viewModel = ConfigurarViewModelGerarDocumentoAnuidadeCobranca(viewModel);
            return View("~/Views/Anuidade/Cobranca/Documento/GerarDespachoCancelamento.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarNotificacaoLancamento", controller)]
        public JsonResult Select2QueryUsuarioFuncionarioCreaMSGerarNotificacaoLancamento(Select2Query param)
        {
            return Json(_usuarioApp.ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmailSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("GerarDespachoCancelamento", controller)]
        public JsonResult Select2QueryUsuarioFuncionarioCreaMSGerarDespachoCancelamento(Select2Query param)
        {
            return Json(_usuarioApp.ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmailSelect2(param), JsonRequestBehavior.AllowGet);
        }

        private GerarDocumentoAnuidadeCobrancaViewModel ConfigurarViewModelGerarDocumentoAnuidadeCobranca(GerarDocumentoAnuidadeCobrancaViewModel viewModel)
        {
            if (viewModel.UsuarioAssinaturaID.HasValue)
            {
                var usuario = _usuarioApp.ObterPorID(viewModel.UsuarioAssinaturaID.Value);
                if (usuario != null) viewModel.UsuariosAssinatura = new List<SelectListItem> { new SelectListItem { Value = usuario.UsuarioID.ToString(), Text = $"{usuario.Cpf.FormatarCPF()} - {usuario.Nome} / E-mail: {usuario.Email}", Selected = true } };
            }

            viewModel.Areas = _areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID);
            if (viewModel.Areas.Count == 1)
                viewModel.Areas.First().Selected = true;

            if (viewModel.AreaCadastroID.HasValue && viewModel.Areas.Any(a => a.Value == viewModel.AreaCadastroID.Value.ToString()))
                viewModel.Areas.First(a => a.Value == viewModel.AreaCadastroID.Value.ToString()).Selected = true;

            return viewModel;
        }
    }
}