namespace MVC.Controllers.Processo.AutoInfracao
{
    using System.Collections.Generic;
    using AutoMapper;
    using Domain.Logic.Entities;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Application.ViewModel.Processo.AutoInfracao.Distribuir.Parecer;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Web.Mvc;
    using Architecture;
    public partial class ProcessoAutoInfracaoController
    {
        [HttpPost]
        [PermissaoAcesso("DistribuirInstrucaoTecnica", _controller)]
        public ActionResult DistribuirInstrucaoTecnica(DistribuirInstrucaoTecnicaProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAutoInfracaoApp.DistribuirInstrucaoTecnica(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID),EAbaVisualizarProcessoAutoInfracao.Histórico));
        }

        [PermissaoAcesso("DistribuirInstrucaoTecnica", _controller)]
        public JsonResult ObterAcessoresTecnicos()
        {
            return Json( Mapper.Map<List<Select2>>(_profissionalSistemaApp.ObterAtivosPorAutorizacaoAnalistaTecnico(ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI)), JsonRequestBehavior.AllowGet);
        }
    }
}