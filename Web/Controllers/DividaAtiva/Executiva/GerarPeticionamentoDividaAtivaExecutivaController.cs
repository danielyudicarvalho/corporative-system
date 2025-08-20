namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.DividaAtiva.Executiva.Peticionamento;
    using Architecture;
    using System;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DividaAtivaExecutivaController
    {
        [PermissaoAcesso("GerarPeticionamento", controller)]
        public ActionResult GerarPeticionamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _cobrancaExecucaoFiscalApp.ObterParaGerarPeticionamento(id);

            if (viewModel.EhValido) return View("~/Views/DividaAtiva/Executiva/Peticionamento/Gerar.cshtml", CarregarColaboradoresOrgaoJulgador(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("GerarPeticionamento", controller)]
        public ActionResult GerarPeticionamento(GerarPeticionamentoDividaAtivaExecutivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = ObterBytesPdfPeticionamento(viewModel);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return View("~/Views/DividaAtiva/Executiva/Peticionamento/Gerar.cshtml", CarregarColaboradoresOrgaoJulgador(viewModel));
            }

            viewModel = _cobrancaExecucaoFiscalApp.GerarPeticionamento(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.DividaAtivaCobrancaExecucaoFiscalID });

            return View("~/Views/DividaAtiva/Executiva/Peticionamento/Gerar.cshtml", CarregarColaboradoresOrgaoJulgador(viewModel));
        }

        [PermissaoAcesso("GerarPeticionamento", controller)]
        public ActionResult VisualizarPdfPeticionamento(GerarPeticionamentoDividaAtivaExecutivaViewModel viewModel)
        {
            viewModel = ObterBytesPdfPeticionamento(viewModel);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            AdicionarPDFNaSessao(File(viewModel.Anexo.Arquivo, "application/pdf"));
            return PartialView("~/Views/DividaAtiva/Executiva/Peticionamento/_PdfPeticionamento.cshtml");
        }

        private GerarPeticionamentoDividaAtivaExecutivaViewModel CarregarColaboradoresOrgaoJulgador(GerarPeticionamentoDividaAtivaExecutivaViewModel viewModel)
        {
            viewModel.Orgaos = _orgaoJulgadorApp.ObterSelectListAtivos();

            var colaboradoresSelecionados = viewModel.Colaboradores.Where(c => c.Selecionado);
            viewModel.Colaboradores = _colaboradorApp.ObterColaboradoresAtivosParaGeracaoDePeticionamentoDividaAtivaExecutiva();

            foreach (var colaborador in colaboradoresSelecionados)
            {
                if (viewModel.Colaboradores.All(c => c.ColaboradorID != colaborador.ColaboradorID)) continue;

                viewModel.Colaboradores.First(c => c.ColaboradorID == colaborador.ColaboradorID).Selecionado = true;
            }

            return viewModel;
        }
        private GerarPeticionamentoDividaAtivaExecutivaViewModel ObterBytesPdfPeticionamento(GerarPeticionamentoDividaAtivaExecutivaViewModel viewModel)
        {
            try
            {
                viewModel.AdicionarRelatorio(new EmitirRelatorio(_cobrancaExecucaoFiscalApp.EmitirRelatorioPeticionamento(viewModel)).ObtemRelatorioBinario());
            }
            catch (Exception)
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o pdf do <strong>peticionamento</strong>!");
            }

            return viewModel;
        }
    }
}