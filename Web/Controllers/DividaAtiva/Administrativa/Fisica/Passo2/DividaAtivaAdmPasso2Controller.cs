namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa.Passo2;
    using Architecture;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo2(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmFisicaApp.ObterParaInformarDadosPasso2(id);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel = ConfigurarViewModelPasso2(viewModel);
            return View("~/Views/DividaAtiva/Administrativa/Passo2/InformacaoProcesso.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller), ValidateInput(false)]
        public ActionResult Passo2(DividaAtivaFisicaPasso2ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (viewModel.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade) viewModel.Anuidades = AnuidadesPasso2;
            viewModel = _dividaAtivaAdmFisicaApp.SalvarDadosPasso2(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido)
            {
                AnuidadesPasso2 = null;
                return RedirectToAction("Passo3", new { id = viewModel.DividaAtivaID });
            }

            viewModel = ConfigurarViewModelPasso2(viewModel);
            return View("~/Views/DividaAtiva/Administrativa/Passo2/InformacaoProcesso.cshtml", viewModel);
        }

        private DividaAtivaFisicaPasso2ViewModel ConfigurarViewModelPasso2(DividaAtivaFisicaPasso2ViewModel viewModel)
        {
            switch (viewModel.TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    if (viewModel.Anuidades.Any())
                        viewModel.Anuidades.ForEach(anuidade => _dividaAtivaAdmFisicaApp.ConfigurarValoresDataPrescricaoAnuidadePasso2(anuidade));

                    AnuidadesPasso2 = viewModel.Anuidades;
                    break;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    viewModel.InstanciasJulgadoras = _processoAIInstanciaJulgadoraApp.ObterTodasAtivas().Select(x => new SelectListItem { Value = x.ProcessoAIInstanciaJulgadoraID.ToString(), Text = x.SiglaComDescricao }).ToList();
                    viewModel.Irregularidades = _irregularidadeFiscalizadaApp.ObterAtivasECanceladasExibindoInfracaoPenalidadePorTipoPessoaSelectList(viewModel.TipoPessoaValorID);
                    break;
            }

            return viewModel;
        }
    }
}