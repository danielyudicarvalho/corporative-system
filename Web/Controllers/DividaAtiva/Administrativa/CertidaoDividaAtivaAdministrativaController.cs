namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities;
    using System;
    using System.Web.Mvc;
    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("GerarCDA", controller)]
        public ActionResult GerarCDA(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmApp.CarregarMemoriaDeCalculoGeracaoCDADividaAtiva(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id, abaAtual = EAbaPainelVisualizacaoDividaAtiva.Certidão_de_Dívida_Ativa });

            return View("~/Views/DividaAtiva/Administrativa/CDA/GerarCDA.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarCDA", controller)]
        public ActionResult GerarCDA(GerarCDADividaAtivaAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmApp.GerarCDA(viewModel, UsuarioLogado);
            if (viewModel.EhValido)
            {
                GerarPdfCDA(viewModel.DividaAtivaID);
                return RedirectToAction("Visualizar", new { id = viewModel.DividaAtivaID, abaAtual = EAbaPainelVisualizacaoDividaAtiva.Certidão_de_Dívida_Ativa });
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/DividaAtiva/Administrativa/CDA/GerarCDA.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarCDA", controller)]
        public ActionResult InformarAnexoCDA(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var podeInformarAnexoCDA = _dividaAtivaAdmApp.PodeInformarAnexoCDA(id);
            if (podeInformarAnexoCDA.EhValido)
                GerarPdfCDA(id);
            else
                EmiteMensagem(podeInformarAnexoCDA.ObterMensagens());

            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Certidão_de_Dívida_Ativa));
        }

        [PermissaoAcesso("GerarCDA", controller)]
        public JsonResult Select2QueryUsuarioFuncionarioCreaMSGerarCDA(Select2Query param)
        {
            return Json(_usuarioApp.ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmailSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("CancelarCDA", controller)]
        public ActionResult CancelarCDA(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _dividaAtivaAdmApp.CancelarCDA(id, UsuarioLogado);
            EmiteMensagem(_dividaAtivaAdmApp.Entidade.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Certidão_de_Dívida_Ativa));
        }

        private void GerarPdfCDA(int id)
        {
            var viewModel = new AnexoCobrancaDividaAtivaViewModel { DividaAtivaID = id };
            viewModel = ObterBytesPdfCDA(viewModel);

            if (viewModel.EhValido)
                viewModel = _dividaAtivaAdmApp.InformarAnexoCDA(viewModel,
                    WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
        }

        private AnexoCobrancaDividaAtivaViewModel ObterBytesPdfCDA(AnexoCobrancaDividaAtivaViewModel viewModel)
        {
            try
            {
                viewModel.AdicionarRelatorio(new EmitirRelatorio(_dividaAtivaAdmApp.EmitirRelatorioCDA(viewModel.DividaAtivaID)).ObtemRelatorioBinario(), ETipoCobrancaDividaAtiva.CDA);
            }
            catch (Exception)
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o pdf da <strong>CDA</strong>!");
            }

            return viewModel;
        }
    }
}