namespace MVC.Controllers.Reuniao.Votacao
{
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Application.ViewModel.Reuniao.Incubencia;
    using Architecture;
    using System;
    using System.Web.Mvc;
    public partial class ReuniaoController
    {
        [PermissaoAcesso("GestaoIncumbencia", controller)]
        public ActionResult GestaoIncumbencia(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = incumbenciaReuniaoApp.ObterPorCodigo(id);

            if (viewModel.EhValido && viewModel.Agenda != null)
                return View("~/Views/Reuniao/Incumbencia/Gerenciar/Visualizar.cshtml", ConfigurarGerenciarIncumbenciaViewModel(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Visualizar", "Reuniao", new { id });
        }

        [HttpGet]
        [PermissaoAcesso("GerarProcessoAdm", controller)]
        public ActionResult GerarProcessoAdm(Guid id)
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = incumbenciaReuniaoApp.ObterPorCodigo(id);

            var documentoPauta = new DocumentoPdf
            {
                Arquivo = new EmitirRelatorio(pautaApp.EmitirRelatorio(viewModel.ReuniaoPautaID)).ObtemRelatorioBinario(),
                TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
            };

            var documentoListaPresenca = new DocumentoPdf
            {
                Arquivo = new EmitirRelatorio(incumbenciaReuniaoApp.EmitirRelatorioListaPresenca(id)).ObtemRelatorioBinario(),
                TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
            };

            viewModel = incumbenciaReuniaoApp.GerarProcessoAdministrativo(id, documentoPauta, documentoListaPresenca, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Incumbencia/Gerenciar/_Visualizar.cshtml", ConfigurarGerenciarIncumbenciaViewModel(viewModel));
        }


        [HttpPost]
        [PermissaoAcesso("InformarUltimoNumero", controller)]
        public ActionResult InformarUltimoNumero(InformarUltimoNumeroDecisaoViewModel viewModel)
        {

            viewModel = incumbenciaReuniaoApp.InformarUltimoNumeroDecisao(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/Reuniao/Incumbencia/Gerenciar/_Visualizar.cshtml", ConfigurarGerenciarIncumbenciaViewModel(incumbenciaReuniaoApp.ObterPorCodigo(viewModel.Codigo)));
        }


        private GerenciarIncumbenciaViewModel ConfigurarGerenciarIncumbenciaViewModel(GerenciarIncumbenciaViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Processo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            return viewModel;
        }

    }
}