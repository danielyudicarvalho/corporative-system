namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using Application.ViewModel.DividaAtiva.TermoConfissao.Novo;
    using Architecture;
    using System.Web.Mvc;
    using System.Linq;
    public partial class DividaAtivaTermoConfissaoController
    {
        [PermissaoAcesso("Incluir", controller)]
        public ActionResult Incluir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            TempData["listaDeProcessoDividaTermoConfissao"] = null;
            return View("~/Views/DividaAtiva/TermoConfissao/Novo/InformarProcesso/InformarProcesso.cshtml", new DividaAtivaTermoConfissaoNovoViewModel());
        }

        [HttpPost, PermissaoAcesso("Incluir", controller)]
        public ActionResult Incluir(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = dividaAtivaTermoConfissaoApp.ValidarProcessosParaGerarTermoConfissao(viewModel);
            if (viewModel.EhValido)
            {
                TempData["listaDeProcessoDividaTermoConfissao"] = viewModel.IdsProcessos;
                return RedirectToAction("Gerar");
            }

            EmiteMensagem(viewModel.ObterMensagens());
            if(viewModel.Processos.Any())
                viewModel.Processos = dividaAtivaTermoConfissaoApp.ObterProcessosPorCpfCnpjOuNomeOuNumeroProcessoOuTipoProcesso(viewModel);
            return View("~/Views/DividaAtiva/TermoConfissao/Novo/InformarProcesso/InformarProcesso.cshtml", viewModel);
        }

        [PermissaoAcesso("Incluir", controller)]
        public ActionResult RetornarParaIndex()
        {
            TempData["listaDeProcessoDividaTermoConfissao"] = null;
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Incluir", controller)]
        public ActionResult PesquisarProcessos(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            viewModel.ValidarFiltrosPesquisa();
            if(viewModel.EhValido)
                viewModel.Processos = dividaAtivaTermoConfissaoApp.ObterProcessosPorCpfCnpjOuNomeOuNumeroProcessoOuTipoProcesso(viewModel);
            else
                EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/DividaAtiva/TermoConfissao/Novo/InformarProcesso/_Processos.cshtml", viewModel);
        }
    }
}