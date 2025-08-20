namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Diaria.Financeiro;
    using Application.ViewModel.Diaria.Manutencao.Financeiro;
    using Architecture;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    public partial class DiariaSolicitacaoController
    {

        [HttpPost, PermissaoAcesso("InformarPagamento", Controller)]
        public ActionResult InformarAnexoPagamento(InformarPagamentoDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = AnexoPagamento;

            if (viewModel.Anexo == null || viewModel.Anexo.Arquivo == null || viewModel.Anexo.Arquivo.Length <= 0)
            {
                viewModel.AdicionarQuebraDeRegra("Nenhum arquivo informado!");
                return AlertErro(viewModel.ObterMensagens());
            }

            viewModel = _diariaSolicitacaoApp.InformarPagamento(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            
            EmiteMensagem(viewModel.ObterMensagens(), !viewModel.EhVisualizacao);

            if(viewModel.EhVisualizacao)
                return Json("ok");

            return PartialView("~/Views/Diaria/Manutencao/Financeiro/_ResultadoPaginacao.cshtml", ConsultaConsultaGestaoFinanceiro(new ConsultaDiariaGestaoFinanceiroViewModel()));
        }

        [PermissaoAcesso("InformarPagamento", Controller)]
        public virtual JsonResult UploadAnexoPagamento()
        {
            if (!UsuarioEstaLogado) return Json(new { status = "erro", error = "Usuário não está logado!" }, JsonRequestBehavior.AllowGet);

            if (Request.Files == null || Request.Files.Count == 0 || Request.Files[0] == null || Request.Files[0].ContentLength <= 0)
                return Json(new { status = "erro", error = "Nenhum arquivo informado!" }, JsonRequestBehavior.AllowGet);

            var arquivo = Request.Files[0];
            using (var inputStream = arquivo.InputStream)
            {
                var stream = inputStream as MemoryStream;
                if (stream == null)
                {
                    stream = new MemoryStream();
                    inputStream.CopyTo(stream);
                }

                var nomes = arquivo.FileName.Split('\\');
                AnexoPagamento = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = stream.ToArray() };

                return Json(new { status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("InformarPagamento", Controller)]
        public virtual JsonResult RemoverAnexoPagamento()
        {

            AnexoPagamento = null;

            return Json(new { status = "ok" }, JsonRequestBehavior.AllowGet);

        }

        private NovoAnexoViewModel AnexoPagamento
        {
            get
            {
                var temp = TempData["AnexoPagamento"] as NovoAnexoViewModel;
                if (temp == null)
                {
                    temp = new NovoAnexoViewModel();
                    TempData["AnexoPagamento"] = temp;
                }

                return temp;
            }
            set { TempData["AnexoPagamento"] = value; }
        }

    }
}