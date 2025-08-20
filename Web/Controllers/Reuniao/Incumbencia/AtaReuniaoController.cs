namespace MVC.Controllers.Reuniao.Votacao
{
    using Architecture;
    using System;
    using System.Web.Mvc;
    public partial class ReuniaoController
    {
        [HttpGet]
        [PermissaoAcesso("GerarAta", controller)]
        public ActionResult GerarAta(Guid id)
        {
            var viewModel = incumbenciaReuniaoApp.GerarAta(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Incumbencia/Gerenciar/_Visualizar.cshtml", ConfigurarGerenciarIncumbenciaViewModel(viewModel));
        }


        [HttpGet]
        [PermissaoAcesso("DownloadAta", controller)]
        public ActionResult DownloadAta(int id)
        {
            return new EmitirRelatorio(incumbenciaReuniaoApp.EmitirRelatorioAta(id));
        }

    }
}