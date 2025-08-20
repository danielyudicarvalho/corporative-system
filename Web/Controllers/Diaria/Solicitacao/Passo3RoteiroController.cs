namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao.Passo.Roteiro;
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo3(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.ObterParaAlterarRoteiro(id);
            if (!viewModel.EhValido) return RedirecionarParaIndex();

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return View("~/Views/Diaria/Solicitacao/Passo/Roteiro/Roteiro.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo3(Passo3RoteiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.InformarRoteiro(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Passo4", new { id = viewModel.DiariaSolicitacaoID });

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return View("~/Views/Diaria/Solicitacao/Passo/Roteiro/Roteiro.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", Controller)]
        public JsonResult ObterMunicipiosPorUF(EUF uf)
        {
            return Json(_municipioApp.ObterPorUFSelect2(uf), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult CarregarModalAdicionarRoteiro(int diariaSolicitacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.ObterParaAdicionarRoteiro(diariaSolicitacaoID);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Diaria/Solicitacao/Passo/Roteiro/_FormModalAdicionarRoteiro.cshtml", ConfigurarViewModelAdicionarRoteiro(viewModel));
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult CarregarModalEditarRoteiro(AdicionarDiariaSolicitacaoRoteiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.ObterRoteiroParaAlterar(viewModel.DiariaSolicitacaoID, viewModel.Numero);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Diaria/Solicitacao/Passo/Roteiro/_FormModalAdicionarRoteiro.cshtml", ConfigurarViewModelAdicionarRoteiro(viewModel));
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult AdicionarAlterarRoteiro(AdicionarDiariaSolicitacaoRoteiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso3 = _diariaSolicitacaoApp.AdicionarAlterarRoteiro(viewModel, UsuarioLogado);
            if (!viewModelPasso3.EhValido) return AlertErro(viewModelPasso3.ObterMensagens());

            EmiteMensagem(viewModelPasso3.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Passo/Roteiro/_Roteiros.cshtml", viewModelPasso3);
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult MarcarRoteiroParaSerCancelado(AdicionarDiariaSolicitacaoRoteiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso3 = _diariaSolicitacaoApp.MarcarRoteiroParaSerCancelado(viewModel, UsuarioLogado);
            if (!viewModelPasso3.EhValido) return AlertErro(viewModelPasso3.ObterMensagens());

            EmiteMensagem(viewModelPasso3.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Passo/Roteiro/_Roteiros.cshtml", viewModelPasso3);
        }

        [PermissaoAcesso("Inserir", Controller)]
        public JsonResult ObterDistanciaDeslocamentoTerrestre(int municipioOrigemID, int municipioDestinoID)
        {
            var distancia = _diariaDeslocamentoTerrestreApp.ObterDistancia(municipioOrigemID, municipioDestinoID);
            var distanciaStr = distancia.HasValue ? $"{distancia} KM" : "Deslocamento terrestre não informado!";

            return Json(distanciaStr, JsonRequestBehavior.AllowGet);
        }

        private AdicionarDiariaSolicitacaoRoteiroViewModel ConfigurarViewModelAdicionarRoteiro(AdicionarDiariaSolicitacaoRoteiroViewModel viewModel)
        {
            if (viewModel.UFOrigemID.HasValue)
                viewModel.MunicipiosOrigem = _municipioApp.ObterPorUF(viewModel.UFOrigemID.Value).ToList();

            if (viewModel.UFDestinoID.HasValue)
                viewModel.MunicipiosDestino = _municipioApp.ObterPorUF(viewModel.UFDestinoID.Value).ToList();

            return viewModel;
        }
    }
}