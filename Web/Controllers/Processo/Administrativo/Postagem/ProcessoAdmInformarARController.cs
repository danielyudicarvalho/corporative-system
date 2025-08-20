namespace MVC.Controllers.Processo.Administrativo.Postagem
{
    using Application.ViewModel.Cadastro.Componentes.Endereco;
    using Application.ViewModel.Processo.Administrativo.Postagem.AR;
    using Architecture;
    using Cadastro.Componentes;
    using Commons.Log;
    using Commons.Util;
    using Newtonsoft.Json;
    using System.Web.Mvc;

    public partial class ProcessoAdmPostagemController
    {
        [PermissaoAcesso("InformarNumeroAR", controller)]
        public ActionResult InformarNumeroAR(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdmPostagemApp.ObterParaInformarNumeroAR(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id });

            return View("~/Views/Processo/Administrativo/Postagem/InformarAR/InformarAR.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("InformarNumeroAR", controller)]
        public ActionResult InformarNumeroAR(InformarNumeroARProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdmPostagemApp.InformarNumeroAR(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAdmPostagemID });

            return View("~/Views/Processo/Administrativo/Postagem/InformarAR/InformarAR.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("CancelarNumeroAR", controller)]
        public ActionResult CancelarNumeroAR(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdmPostagemApp.CancelarNumeroAR(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            var viewModelVisualizar = _processoAdmPostagemApp.ObterParaVisualizar(id);
            viewModelVisualizar.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Processo/Administrativo/Postagem/Visualizar/_Visualizar.cshtml", viewModelVisualizar);
        }

        [PermissaoAcesso("InformarNumeroAR", controller)]
        public ActionResult ObterEndereco(string cep)
        {
            var enderecoViewModel = new EnderecoController().ObterEnderecoViewModel(cep);
            return PartialView("~/Views/Processo/Administrativo/Postagem/InformarAR/_Endereco.cshtml", new InformarNumeroARProcessoAdmViewModel { Endereco = enderecoViewModel });
        }

        [PermissaoAcesso("InformarNumeroAR", controller)]
        public ActionResult CopiarEndereco(string end)
        {
            EnderecoViewModel viewModel;
            try
            {
                viewModel = JsonConvert.DeserializeObject<EnderecoViewModel>(end);
            }
            catch (JsonSerializationException ex)
            {
                AdicionarMensagem("Não foi possível copiar o endereco!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
                return AlertErro(ObterMensagens());
            }

            return PartialView("~/Views/Processo/Administrativo/Postagem/InformarAR/_Endereco.cshtml", new InformarNumeroARProcessoAdmViewModel { Endereco = viewModel });
        }
    }
}