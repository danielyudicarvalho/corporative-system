namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using System.Linq;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Application.ViewModel.DividaAtiva.TermoConfissao.Novo;
    using Architecture;
    using System.Web.Mvc;
    public partial class DividaAtivaTermoConfissaoController
    {
        [PermissaoAcesso("IncluirRecuperacaoCredito", controller)]
        public ActionResult IncluirRecuperacaoCredito()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");


            var calendario = calendarioApp.ObterValidoPorTipo(ETipoCalendario.Recuperação_de_Crédito);
            if (calendario == null)
            {
                AdicionarMensagem($"Não foi encontrado calendário válido para a {ETipoCalendario.Recuperação_de_Crédito.Descricao()}!",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            TempData["listaDeProcessoDividaTermoConfissao"] = null;
            return View("~/Views/DividaAtiva/TermoConfissao/RecuperacaoCredito/InformarProcesso.cshtml", new DividaAtivaTermoConfissaoNovoViewModel());
        }

        [HttpPost, PermissaoAcesso("IncluirRecuperacaoCredito", controller)]
        public ActionResult IncluirRecuperacaoCredito(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = dividaAtivaTermoConfissaoApp.ValidarProcessosParaGerarTermoConfissaoRecuperacaoCredito(viewModel);
            if (viewModel.EhValido)
            {
                TempData["listaDeProcessoDividaTermoConfissao"] = viewModel.IdsProcessos;
                return RedirectToAction("GerarRecuperacaoCredito");
            }

            EmiteMensagem(viewModel.ObterMensagens());
            if(viewModel.IdsProcessos.Any())
                viewModel.Processos = dividaAtivaTermoConfissaoApp.ObterProcessosPorCpfCnpjOuNomeOuNumeroProcessoOuTipoProcesso(viewModel);
            return View("~/Views/DividaAtiva/TermoConfissao/RecuperacaoCredito/InformarProcesso.cshtml", viewModel);
        }

        [PermissaoAcesso("IncluirRecuperacaoCredito", controller)]
        public ActionResult PesquisarProcessosRecuperacaoCredito(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            viewModel.ValidarFiltrosPesquisa();
            if(viewModel.EhValido)
                viewModel.Processos = dividaAtivaTermoConfissaoApp.ObterProcessosPorCpfCnpjOuNomeOuNumeroProcessoOuTipoProcesso(viewModel);
            else
                EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/DividaAtiva/TermoConfissao/RecuperacaoCredito/_Processos.cshtml", viewModel);
        }
    }
}