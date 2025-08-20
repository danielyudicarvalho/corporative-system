namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.Anuidade.Cobranca.Divida;
    using Application.ViewModel.Anuidade.Cobranca.EnviarDividaAtiva;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("GerarProcessoAnuidade", controller)]
        public ActionResult ListarAnuidadeCobranca()
        {
         
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
           
            return View("~/Views/DividaAtiva/Administrativa/Anuidade/Lista.cshtml");
        }

        [HttpPost, PermissaoAcesso("GerarProcessoAnuidade", controller)]
        public ActionResult ConsultaAnuidadeCobrancaPaginacao(ConsultaCobrancaParaEnviarParaDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = consultaAnuidadeCobrancaParaEnviarParaDividaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/DividaAtiva/Administrativa/Anuidade/_ResultadoPesquisa.cshtml", viewModel);
        }       

        [PermissaoAcesso("GerarProcessoAnuidade", controller)]
        public ActionResult GerarProcessoAnuidade(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _gerarProcessoDvAtivaAnuidadeApp.ObterPorIDParaEncaminharParaDividaAtiva(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel = _gerarProcessoDvAtivaAnuidadeApp.CalcularValorDevidoAnuidade(viewModel, UsuarioLogado.UsuarioID);
            return View("~/Views/DividaAtiva/Administrativa/Anuidade/Gerar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarProcessoAnuidade", controller)]
        public ActionResult GerarProcessoAnuidade(EnviarDividaAtivaAnuidadeCobrancaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _gerarProcessoDvAtivaAnuidadeApp.Gerar(viewModel.AnuidadeCobrancaID, UsuarioLogado);
            EmiteMensagem(_gerarProcessoDvAtivaAnuidadeApp.Entidade.ObterMensagens());

            if (!_gerarProcessoDvAtivaAnuidadeApp.Entidade.EhValido) return View("~/Views/DividaAtiva/Administrativa/Anuidade/Gerar.cshtml", viewModel);

            return RedirectToAction("ListarAnuidadeCobranca");
        }


        [HttpPost, PermissaoAcesso("GerarProcessoAnuidade", controller)]
        public ActionResult GerarProcessosAnuidade(ConsultaCobrancaParaEnviarParaDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _gerarProcessoDvAtivaAnuidadeApp.Gerar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());


            viewModel = consultaAnuidadeCobrancaParaEnviarParaDividaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/DividaAtiva/Administrativa/Anuidade/_ResultadoPesquisa.cshtml", viewModel);

        }
    }
}