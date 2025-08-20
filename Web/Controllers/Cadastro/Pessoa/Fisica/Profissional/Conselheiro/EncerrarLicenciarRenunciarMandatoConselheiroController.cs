namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional.Conselheiro
{
    using Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro;
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Web.Mvc;
    public partial class ConselheiroController
    {
        [HttpGet, PermissaoAcesso("EncerrarLicenciarRenunciarMandato", _controller)]
        public ActionResult EncerrarLicenciarRenunciarMandato(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _conselheiroApp.ObterParaEncerrarLicenciarRenunciarMandato(id);
            if (viewModel.EhValido) return View("~/Views/Cadastro/ProfissionalSistema/Conselheiro/EncerrarLicenciarRenunciarMandato/EncerrarLicenciarRenunciarMandato.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id = viewModel.ObterIDConselheiroParaVisualizar() });
        }

        [HttpGet, PermissaoAcesso("EncerrarLicenciarRenunciarMandato", _controller)]
        public ActionResult CarregarFormularioEncerrarLicenciarRenunciarMandato(ESituacaoEncerrarLicenciarRenunciarMandatoConselheiro situacaoValorID, bool deveInformarMotivoParaEncerrar)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Cadastro/ProfissionalSistema/Conselheiro/EncerrarLicenciarRenunciarMandato/_EncerrarLicenciarRenunciarMandato.cshtml", new EncerrarLicenciarRenunciarMandatoConselheiroViewModel
            {
                SituacaoValorID = situacaoValorID,
                Motivos = _motivoApp.ObterAtivosPorTipoEValorIDSelectListItem(ETipoMotivo.Atualizar_Situação_Conselheiro, (int)situacaoValorID),
                DeveInformarMotivoParaEncerrar =  deveInformarMotivoParaEncerrar
            });
        }

        [HttpPost, PermissaoAcesso("EncerrarLicenciarRenunciarMandato", _controller)]
        public ActionResult EncerrarLicenciarRenunciarMandato(EncerrarLicenciarRenunciarMandatoConselheiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _conselheiroApp.EncerrarLicenciarRenunciarMandato(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ObterIDConselheiroParaVisualizar() });

            viewModel.Motivos = _motivoApp.ObterAtivosPorTipoEValorIDSelectListItem(ETipoMotivo.Atualizar_Situação_Conselheiro, (int)(viewModel.SituacaoValorID ?? 0));
            return View("~/Views/Cadastro/ProfissionalSistema/Conselheiro/EncerrarLicenciarRenunciarMandato/EncerrarLicenciarRenunciarMandato.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("ProrrogarLicenciamento", _controller)]
        public ActionResult ProrrogarLicenciamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _conselheiroApp.ObterParaProrrogarLicenciamentoMandato(id);
            if (viewModel.EhValido)
            {
                viewModel.Motivos = _motivoApp.ObterAtivosPorTipoEValorIDSelectListItem(ETipoMotivo.Atualizar_Situação_Conselheiro, (int)ESituacaoEncerrarLicenciarRenunciarMandatoConselheiro.LICENCIADO);
                return View("~/Views/Cadastro/ProfissionalSistema/Conselheiro/ProrrogarLicenciamento.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new {id = viewModel.ObterIDConselheiroParaVisualizar()});
        }

        [HttpPost, PermissaoAcesso("ProrrogarLicenciamento", _controller)]
        public ActionResult ProrrogarLicenciamento(EncerrarLicenciarRenunciarMandatoConselheiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _conselheiroApp.ProrrogarLicenciamentoMandato(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ObterIDConselheiroParaVisualizar() });

            viewModel.Motivos = _motivoApp.ObterAtivosPorTipoEValorIDSelectListItem(ETipoMotivo.Atualizar_Situação_Conselheiro, (int)ESituacaoEncerrarLicenciarRenunciarMandatoConselheiro.LICENCIADO);
            return View("~/Views/Cadastro/ProfissionalSistema/Conselheiro/ProrrogarLicenciamento.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("RetornarLicenciamento", _controller)]
        public ActionResult RetornarLicenciamento(RetornarLicenciamentoConselheiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _conselheiroApp.RetornarLicenciamento(viewModel, UsuarioLogado);

            if (!viewModelVisualizar.EhValido) return AlertErro(viewModelVisualizar.ObterMensagens());

            EmiteMensagem(viewModelVisualizar.ObterMensagens());
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Conselheiro/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModelVisualizar));
        }
    }
}