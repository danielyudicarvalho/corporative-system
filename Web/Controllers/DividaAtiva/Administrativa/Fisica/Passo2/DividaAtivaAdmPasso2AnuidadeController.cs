namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa.Passo2;
    using Architecture;
    using Commons.Util;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarAnuidadePasso2(DividaAtivaAnuidadeFisicaPasso2ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmFisicaApp.ConfigurarValoresDataPrescricaoAnuidadePasso2(viewModel);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel.DividaAtivaAnuidadeID = AnuidadesPasso2.Count + 1;
            AnuidadesPasso2.Add(viewModel);
            AdicionarMensagem("Anuidade adicionada com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem(true);
            var anuidades = new DividaAtivaFisicaPasso2ViewModel { Anuidades = AnuidadesPasso2 };
            return PartialView("~/Views/DividaAtiva/Administrativa/Passo2/_Anuidades.cshtml", anuidades);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverAnuidadePasso2(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var anuidade = AnuidadesPasso2.FirstOrDefault(x => x.DividaAtivaAnuidadeID == id);
            if (anuidade != null)
            {
                AnuidadesPasso2.Remove(anuidade);
                AdicionarMensagem("Anuidade removida com sucesso!", ETipoMensagem.SUCESSO);
                EmiteMensagem(true);
            }

            var anuidades = new DividaAtivaFisicaPasso2ViewModel { Anuidades = AnuidadesPasso2 };
            return PartialView("~/Views/DividaAtiva/Administrativa/Passo2/_Anuidades.cshtml", anuidades);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterValorAnuidadePasso2(int dividaAtivaID, int exercicio)
        {
            return Json((!UsuarioEstaLogado ? 0 :_dividaAtivaAdmFisicaApp.ObterValorAnuidadePasso2(dividaAtivaID, exercicio)).ToString("F").Replace(".", ","), JsonRequestBehavior.AllowGet);
        }

        private List<DividaAtivaAnuidadeFisicaPasso2ViewModel> AnuidadesPasso2
        {
            get
            {
                var anuidades = Session["AnuidadesDividaAtivaAdmPasso2"] as List<DividaAtivaAnuidadeFisicaPasso2ViewModel>;
                if (anuidades == null)
                {
                    anuidades = new List<DividaAtivaAnuidadeFisicaPasso2ViewModel>();
                    Session["AnuidadesDividaAtivaAdmPasso2"] = anuidades;
                }

                return anuidades;
            }
            set { Session["AnuidadesDividaAtivaAdmPasso2"] = value; }
        }
    }
}