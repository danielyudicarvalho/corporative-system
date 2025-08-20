namespace MVC.Controllers.Reuniao.Votacao
{
    using Architecture;
    using System;
    using System.Web.Mvc;
    using Application.ViewModel.Reuniao.Votacao;
    public partial class ReuniaoController 
    {
        [HttpGet, PermissaoAcesso("ColocarEmVotacao", controller)]
        public ActionResult ColocarEmVotacao(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaColocarEmVotacao(id);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.Codigo });

            return View("~/Views/Reuniao/Votacao/EmVotacao/ColocarEmVotacao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("ColocarEmVotacao", controller)]
        public ActionResult ColocarEmVotacao(ColocarEmVotacaoReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _reuniaoApp.ColocarEmVotacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("GerenciarVotacao", new {id = viewModel.Codigo});

            viewModel.ItensGrupo = _reuniaoApp.ObterParaColocarEmVotacao(viewModel.Codigo)?.ItensGrupo;
            viewModel.ItensDoGrupo = _reuniaoApp.ObterItensAtivosParaColocarEmVotacao(viewModel.Codigo, viewModel.ItemGrupoID??0)?.ItensDoGrupo;

            return View("~/Views/Reuniao/Votacao/EmVotacao/ColocarEmVotacao.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("ColocarEmVotacao", controller)]
        public ActionResult ObterItensAtivosParaColocarEmVotacao(Guid codigo, int itemPaiID)
        {
            var viewModel = _reuniaoApp.ObterItensAtivosParaColocarEmVotacao(codigo, itemPaiID);

            EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/Reuniao/Votacao/EmVotacao/_Itens.cshtml", viewModel);
        }
    }
}