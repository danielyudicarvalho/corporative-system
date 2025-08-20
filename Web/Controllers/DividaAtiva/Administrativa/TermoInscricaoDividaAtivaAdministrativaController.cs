namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Domain.Logic.Entities;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca.TermoInscricao;
    using Cadastro.Componentes;
    using System;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("GerarTermoInscricao", controller)]
        public ActionResult GerarTermoInscricao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmApp.ObterParaGerarTermoInscricao(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id, abaAtual = EAbaPainelVisualizacaoDividaAtiva.Termo_de_Inscrição });

            return View("~/Views/DividaAtiva/Administrativa/Cobranca/Termo/Gerar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarTermoInscricao", controller)]
        public ActionResult GerarTermoInscricao(GerarTermoInscricaoDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmApp.GerarTermoInscricao(viewModel, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                PreencherCampoUsuarioTermo(ref  viewModel);
                return View("~/Views/DividaAtiva/Administrativa/Cobranca/Termo/Gerar.cshtml", viewModel);
            }

            GerarPDFTermo(viewModel.DividaAtivaID);
            return RedirectToAction("Visualizar", new { id = viewModel.DividaAtivaID, abaAtual = EAbaPainelVisualizacaoDividaAtiva.Termo_de_Inscrição });

        }

        [PermissaoAcesso("GerarTermoInscricao", controller)]
        public ActionResult InformarAnexoTermoInscricao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            GerarPDFTermo(id);

            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Termo_de_Inscrição));
        }

        [PermissaoAcesso("GerarTermoInscricao", controller)]
        public ActionResult ConsultarEnderecoTermo(string cep)
        {
            var enderecoViewModel = new EnderecoController().ObterEnderecoViewModel(cep);
            return PartialView("~/Views/DividaAtiva/Administrativa/Cobranca/Termo/_Endereco.cshtml", new GerarTermoInscricaoDividaAtivaViewModel { Endereco = enderecoViewModel });
        }

        [PermissaoAcesso("GerarTermoInscricao", controller)]
        public JsonResult Select2QueryUsuarioAssinadorTermo(Select2Query param)
        {
            return Json(_usuarioApp.ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmailSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("CancelarTermoInscricao", controller)]
        public ActionResult CancelarTermoInscricao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmApp.CancelarTermoInscricao(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Termo_de_Inscrição));
        }

        private void PreencherCampoUsuarioTermo(ref GerarTermoInscricaoDividaAtivaViewModel viewModel)
        {
            if (!viewModel.UsuarioAssinadorID.HasValue) return;

            var usuario = _usuarioApp.ObterPorID(viewModel.UsuarioAssinadorID.Value);
            viewModel.UsuariosAssinatura.Add(new SelectListItem { Value = viewModel.UsuarioAssinadorID.Value.ToString(), Text = usuario?.Nome, Selected = true });
        }


        private void GerarPDFTermo(int id)
        {
            var viewModel = new AnexoCobrancaDividaAtivaViewModel { DividaAtivaID = id };
            viewModel = ObterBytesPdfTermo(viewModel);
            if (viewModel.EhValido) viewModel = _dividaAtivaAdmApp.InformarAnexoTermoInscricao(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
        }


        private AnexoCobrancaDividaAtivaViewModel ObterBytesPdfTermo(AnexoCobrancaDividaAtivaViewModel viewModel)
        {
            try
            {
                viewModel.AdicionarRelatorio(new EmitirRelatorio(_dividaAtivaAdmApp.EmitirRelatorioTermoInscricao(viewModel.DividaAtivaID)).ObtemRelatorioBinario(), ETipoCobrancaDividaAtiva.Termo_de_Inscrição);
            }
            catch (Exception)
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o pdf do <strong>Termo de inscrição</strong>!");
            }

            return viewModel;
        }
    }
}