namespace MVC.Controllers.Processo.Administrativo.Postagem
{
    using System.Collections.Generic;
    using AutoMapper;
    using Application.ViewModel.Processo.Administrativo.Postagem.Relatorio;
    using Architecture;
    using System.Linq;
    using System.Web.Mvc;
    public partial class ProcessoAdmPostagemController
    {
        [PermissaoAcesso("GerarRelatorioPostagem", controller)]
        public ActionResult GerarRelatorioPostagem()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new GerarRelatorioPostagemProcessoAdmViewModel { Areas = _areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID) };

            if (viewModel.AreaID.HasValue)
                viewModel.Vinculos = _processoAdmPostagemApp.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoAdm(viewModel.AreaID.Value,viewModel.UsuarioCadastroDocumentoID);

            return View("~/Views/Processo/Administrativo/Postagem/Relatorio/Gerar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarRelatorioPostagem", controller)]
        public ActionResult GerarRelatorioPostagem(GerarRelatorioPostagemProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdmPostagemApp.GerarRelatorioPostagem(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            viewModel.Areas = _areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID);


            if (viewModel.UsuarioCadastroDocumentoID.HasValue && viewModel.AreaID.HasValue)
                viewModel.Usuarios = Mapper.Map<IList<SelectListItem>>(_usuarioApp.ObterParaGerarRelatorioPostagemPorAreaSelect2(viewModel.AreaID.Value));

            return View("~/Views/Processo/Administrativo/Postagem/Relatorio/Gerar.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarRelatorioPostagem", controller)]
        public ActionResult ObterControlesDePostagem(int areaID, int? usuarioCadastroID = null)
        {
            var viewModel = new GerarRelatorioPostagemProcessoAdmViewModel { Vinculos = _processoAdmPostagemApp.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoAdm(areaID,usuarioCadastroID).ToList() };
            return PartialView("~/Views/Processo/Administrativo/Postagem/Relatorio/_ResultadoConsulta.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarRelatorioPostagem", controller)]
        public JsonResult ObterUsuarioCadastrouDocumentoPorAreaSelect2(int areaID)
        {
            return Json(_usuarioApp.ObterParaGerarRelatorioPostagemPorAreaSelect2(areaID), JsonRequestBehavior.AllowGet);
        }
    }
}