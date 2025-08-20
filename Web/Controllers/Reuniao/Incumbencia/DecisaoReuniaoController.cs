namespace MVC.Controllers.Reuniao.Votacao
{
    using Domain.Logic.ConstantTypes.Reuniao;
    using Architecture;
    using System;
    using System.Web.Mvc;
    using Application.ViewModel.Reuniao.Incubencia.Decisao;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    public partial class ReuniaoController
    {
        [HttpGet]
        [PermissaoAcesso("GerarDecisao", controller)]
        public ActionResult GerarDecisao(Guid id)
        {
            var viewModel = incumbenciaReuniaoApp.GerarDecisaoGenerica(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Incumbencia/Gerenciar/_Visualizar.cshtml", ConfigurarGerenciarIncumbenciaViewModel(viewModel));
        }

        [HttpGet]
        [PermissaoAcesso("GerarDecisaoAI", controller)]
        public ActionResult GerarDecisaoAI(Guid id)
        {
            var viewModel = incumbenciaReuniaoApp.GerarDecisaoAI(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Incumbencia/Gerenciar/_Visualizar.cshtml", ConfigurarGerenciarIncumbenciaViewModel(viewModel));
        }

        [HttpGet]
        [PermissaoAcesso("GerarDecisaoAtendimento", controller)]
        public ActionResult GerarDecisaoAtendimento(Guid id)
        {
            var viewModel = incumbenciaReuniaoApp.GerarDecisaoAtendimento(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Incumbencia/Gerenciar/_Visualizar.cshtml", ConfigurarGerenciarIncumbenciaViewModel(viewModel));
        }

        [HttpGet]
        [PermissaoAcesso("GerarDecisaoProcessoAdm", controller)]
        public ActionResult GerarDecisaoProcessoAdm(Guid id)
        {
            var viewModel = incumbenciaReuniaoApp.GerarDecisaoProcessoAdm(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Incumbencia/Gerenciar/_Visualizar.cshtml", ConfigurarGerenciarIncumbenciaViewModel(viewModel));
        }


        [HttpGet]
        [PermissaoAcesso("FinalizarDecisao", controller)]
        public ActionResult FinalizarDecisao(Guid id)
        {
            var viewModel = incumbenciaReuniaoApp.ObterParaFinalizarDecisaoPorTipoProcesso(id, ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Reuniao/Incumbencia/Decisao/Finalizar.cshtml", viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("FinalizarDecisao", controller)]
        public ActionResult FinalizarDecisao(FinalizarDecisaoReuniaoViewModel viewModel)
        {
            viewModel = incumbenciaReuniaoApp.FinalizarDecisaoGenerica(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            viewModel = incumbenciaReuniaoApp.ObterParaFinalizarDecisaoPorTipoProcesso(viewModel.Codigo, ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica, UsuarioLogado);

            return View("~/Views/Reuniao/Incumbencia/Decisao/Finalizar.cshtml", viewModel);
        }


        [HttpGet]
        [PermissaoAcesso("FinalizarDecisaoAI", controller)]
        public ActionResult FinalizarDecisaoAI(Guid id)
        {
            var viewModel = incumbenciaReuniaoApp.ObterParaFinalizarDecisaoPorTipoProcesso(id,ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Reuniao/Incumbencia/Decisao/ProcessoAI/Finalizar.cshtml",viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("FinalizarDecisaoAI", controller)]
        public ActionResult FinalizarDecisaoAI(FinalizarDecisaoReuniaoViewModel viewModel)
        {
            viewModel = incumbenciaReuniaoApp.FinalizarDecisaoProcessoAI(viewModel,WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            viewModel = incumbenciaReuniaoApp.ObterParaFinalizarDecisaoPorTipoProcesso(viewModel.Codigo,ETipoProcessoReuniaoConfiguradorPauta.Auto_Infração, UsuarioLogado);

            return View("~/Views/Reuniao/Incumbencia/Decisao/ProcessoAI/Finalizar.cshtml", viewModel);
        }


        [HttpGet]
        [PermissaoAcesso("FinalizarDecisaoAtendimento", controller)]
        public ActionResult FinalizarDecisaoAtendimento(Guid id)
        {
            var viewModel = incumbenciaReuniaoApp.ObterParaFinalizarDecisaoPorTipoProcesso(id,ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento,UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Reuniao/Incumbencia/Decisao/ProcessoAtendimento/Finalizar.cshtml", viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("FinalizarDecisaoAtendimento", controller)]
        public ActionResult FinalizarDecisaoAtendimento(FinalizarDecisaoReuniaoViewModel viewModel)
        {
            viewModel = incumbenciaReuniaoApp.FinalizarDecisaoProcessoAtendimento(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            viewModel = incumbenciaReuniaoApp.ObterParaFinalizarDecisaoPorTipoProcesso(viewModel.Codigo,ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento, UsuarioLogado);

            return View("~/Views/Reuniao/Incumbencia/Decisao/ProcessoAtendimento/Finalizar.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("FinalizarDecisaoProcessoAdm", controller)]
        public ActionResult FinalizarDecisaoProcessoAdm(Guid id)
        {
            var viewModel = incumbenciaReuniaoApp.ObterParaFinalizarDecisaoPorTipoProcesso(id, ETipoProcessoReuniaoConfiguradorPauta.Processo_Administrativo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Reuniao/Incumbencia/Decisao/ProcessoAdm/Finalizar.cshtml", viewModel);
        }


        [HttpPost]
        [PermissaoAcesso("FinalizarDecisaoProcessoAdm", controller)]
        public ActionResult FinalizarDecisaoProcessoAdm(FinalizarDecisaoReuniaoViewModel viewModel)
        {
            viewModel = incumbenciaReuniaoApp.FinalizarDecisaoProcessoAdministrativo(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            viewModel = incumbenciaReuniaoApp.ObterParaFinalizarDecisaoPorTipoProcesso(viewModel.Codigo, ETipoProcessoReuniaoConfiguradorPauta.Processo_Administrativo, UsuarioLogado);

            return View("~/Views/Reuniao/Incumbencia/Decisao/ProcessoAdm/Finalizar.cshtml", viewModel);
        }


        [HttpGet]
        [PermissaoAcesso("EditarDecisao", controller)]
        public ActionResult EditarDecisao(Guid id, int reuniaoDecisaoItemID)
        {
            var viewModel = incumbenciaReuniaoApp.ObterParaEditarDecisao(id, reuniaoDecisaoItemID);

            if (viewModel.SituacaoPenalidadeValorID.HasValue )
                viewModel.Motivos = processoMotivoApp.ObterAtivosPorSituacaoRelatoJulgamento((ESituacaoPenalidadeComSituacaoRelato)viewModel.SituacaoPenalidadeValorID);

            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Reuniao/Incumbencia/Decisao/Editar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("EditarDecisao", controller)]
        public ActionResult EditarDecisao(EditarDecisaoReuniaoViewModel viewModel)
        {
            viewModel = incumbenciaReuniaoApp.EditarDecisao(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction(viewModel.ObterAcaoRetorno(), new {id = viewModel.Codigo});

            if (viewModel.SituacaoPenalidadeValorID.HasValue)
                viewModel.Motivos = processoMotivoApp.ObterAtivosPorSituacaoRelatoJulgamento((ESituacaoPenalidadeComSituacaoRelato)viewModel.SituacaoPenalidadeValorID);

            return View("~/Views/Reuniao/Incumbencia/Decisao/Editar.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("GerarPdfDecisao", controller)]
        public ActionResult GerarPdfDecisao(Guid codigo, ETipoProcessoReuniaoConfiguradorPauta tipoProcesso)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = incumbenciaReuniaoApp.GerarPdfDecisoesReuniaoPorTipo(codigo, tipoProcesso, UsuarioLogado);
            
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            AdicionarPDFNaSessao(File(viewModel.NovoPdf, "application/pdf"));

            return PartialView("_ImprimirRelatorio");
        }
    }
}