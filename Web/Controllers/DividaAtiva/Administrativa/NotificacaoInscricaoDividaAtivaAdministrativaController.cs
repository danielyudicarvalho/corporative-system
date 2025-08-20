namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Cadastro.Componentes;
    using System;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca.Notificacao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("GerarNotificacaoInscricao", controller)]
        public ActionResult GerarNotificacaoInscricao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmApp.ObterParaGerarNotificacaoInscricao(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id, abaAtual = EAbaPainelVisualizacaoDividaAtiva.Notificação_de_Inscrição });

            return View("~/Views/DividaAtiva/Administrativa/Cobranca/Notificacao/Gerar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarNotificacaoInscricao", controller)]
        public ActionResult GerarNotificacaoInscricao(GerarNotificacaoInscricaoDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmApp.GerarNotificacaoInscricao(viewModel, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return View("~/Views/DividaAtiva/Administrativa/Cobranca/Notificacao/Gerar.cshtml", viewModel);
            }

            AnexarPdfNotificacaoECriarVinculoPostagem(viewModel.DividaAtivaID);
            return RedirectToAction("Visualizar", new { id = viewModel.DividaAtivaID, abaAtual = EAbaPainelVisualizacaoDividaAtiva.Notificação_de_Inscrição });

        }

        [PermissaoAcesso("CancelarNotificacaoInscricao", controller)]
        public ActionResult CancelarNotificacaoInscricao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _dividaAtivaAdmApp.CancelarNotificacaoInscricao(id, UsuarioLogado);
            EmiteMensagem(_dividaAtivaAdmApp.Entidade.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Notificação_de_Inscrição));
        }

        [PermissaoAcesso("GerarNotificacaoInscricao", controller)]
        public ActionResult InformarAnexoECriarVinculoDePostagemNotificacaoInscricao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            AnexarPdfNotificacaoECriarVinculoPostagem(id);

            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Notificação_de_Inscrição));
        }

        [PermissaoAcesso("GerarNotificacaoInscricao", controller)]
        public ActionResult ConsultarEnderecoNotificacao(string cep)
        {
            var enderecoViewModel = new EnderecoController().ObterEnderecoViewModel(cep);
            return PartialView("~/Views/DividaAtiva/Administrativa/Cobranca/Notificacao/_Endereco.cshtml", new GerarNotificacaoInscricaoDividaAtivaViewModel { Endereco = enderecoViewModel });
        }

        private void AnexarPdfNotificacaoECriarVinculoPostagem(int id)
        {
            var viewModel = new AnexoCobrancaDividaAtivaViewModel { DividaAtivaID = id };
            viewModel = ObterBytesPdfNotificacao(viewModel);
            if (viewModel.EhValido) viewModel = _dividaAtivaAdmApp.InformarAnexoECriarVinculoDePostagemNotificacaoInscricao(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
        }


        private AnexoCobrancaDividaAtivaViewModel ObterBytesPdfNotificacao(AnexoCobrancaDividaAtivaViewModel viewModel)
        {
            try
            {
                viewModel.AdicionarRelatorio(new EmitirRelatorio(_dividaAtivaAdmApp.EmitirRelatorioNotificacaoInscricao(viewModel.DividaAtivaID)).ObtemRelatorioBinario(), ETipoCobrancaDividaAtiva.Notificação_de_Inscrição);
            }
            catch (Exception)
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o pdf da <strong>Notificação</strong>!");
            }

            return viewModel;
        }
    }
}