namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Diaria.Reembolso;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using System;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("InformarPagamento", Controller)]
        public virtual JsonResult InformarAnexoPagamentoReembolso(int diariaReembolsoID)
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
                var anexo = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = stream.ToArray() };
                var viewModel = _reembolsoApp.InformarPagamento(diariaReembolsoID, anexo, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
                EmiteMensagem(viewModel.ObterMensagens());

                return viewModel.EhValido ?
                    Json(new { status = "ok" }, JsonRequestBehavior.AllowGet) :
                    Json(new { status = "erro", error = viewModel.ObterMensagensPorExtenso() }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("InformarPagamento", Controller)]
        public ActionResult InformarAnexoPagamentoReembolsoPelaVisualizacao(AnalisarReembolsoDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelConsulta = _reembolsoApp.InformarPagamento(viewModel.DiariaReembolsoID, AnexoComprovantePagamentoReembolso, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            if (!viewModelConsulta.EhValido) return AlertErro(viewModelConsulta.ObterMensagens());

            AnexoComprovantePagamentoReembolso = null;
            EmiteMensagem(viewModelConsulta.ObterMensagens());
            var viewModelVisualizacao = _diariaSolicitacaoApp.ObterParaVisualizar(viewModel.Codigo);
            return PartialView("~/Views/Diaria/Solicitacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModelVisualizacao, EAbaPainelVisualizacaoDiaria.Reembolso));
        }

        [PermissaoAcesso("InformarPagamento", Controller)]
        public virtual JsonResult UploadAnexoComprovantePagamentoReembolso()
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
                AnexoComprovantePagamentoReembolso = new NovoAnexoViewModel
                {
                    NomeArquivo = nomes.Last(),
                    Arquivo = stream.ToArray(),
                    ArquivoID = Guid.NewGuid()
                };
                return Json(new { arquivoID = AnexoComprovantePagamentoReembolso.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        private NovoAnexoViewModel AnexoComprovantePagamentoReembolso
        {
            get
            {
                var anx = Session["AnexoComprovantePagamentoReembolso"];
                return (anx != null ? (NovoAnexoViewModel)Session["AnexoComprovantePagamentoReembolso"] : null);
            }
            set { Session["AnexoComprovantePagamentoReembolso"] = value; }
        }
    }
}