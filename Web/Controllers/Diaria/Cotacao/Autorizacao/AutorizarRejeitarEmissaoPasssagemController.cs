namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Cotacao;
    using Application.ViewModel.Diaria.Manutencao.Cotacao.AguardandoAutorizacao;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [HttpPost, PermissaoAcesso("AguardandoAutorizacaoPassagem", Controller)]
        public ActionResult AutorizarEmissaoPassagem(ConsultaCotacaoAguardandoAutorizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cotacaoPassagemApp.AutorizarEmissaoPassagem(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Cotacao/Autorizacao/Manutencao/_ResultadoPaginacao.cshtml", ConsultaAguardandoAutorizacaoPassagem(viewModel));
        }

        [PermissaoAcesso("AguardandoAutorizacaoPassagem", Controller)]
        public JsonResult Select2QueryMotivosRejeitarEmissaoPassagem()
        {
            return Json(_diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Rejeitar_emissão_de_Passagem).Select(x => new Select2 { text = x.Text, id = x.Value }), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("AguardandoAutorizacaoPassagem", Controller)]
        public ActionResult RejeitarEmissaoPassagem(RejeitarEmissaoPassagemDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cotacaoPassagemApp.RejeitarEmissaoPassagem(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Cotacao/Autorizacao/Manutencao/_ResultadoPaginacao.cshtml", ConsultaAguardandoAutorizacaoPassagem(viewModel));
        }
    }
}