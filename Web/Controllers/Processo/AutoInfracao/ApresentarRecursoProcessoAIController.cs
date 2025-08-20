namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Processo.AutoInfracao.ApresentarRecurso;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("ApresentarRecurso", _controller)]
        public ActionResult ApresentarRecurso(int id, InformarNumeroProtocoloProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var apresentarRecursoViewModel = _processoAutoInfracaoApp.ObterParaApresentarRecurso(viewModel.NumeroProtocolo, viewModel.CpfCnpj, UsuarioLogado);
            if (!apresentarRecursoViewModel.EhValido)
            {
                EmiteMensagem(apresentarRecursoViewModel.ObterMensagens());
                return RedirectToAction(UsuarioLogado.EhEmpresaSistema || UsuarioLogado.EhProfissionalSistema ? "VisualizarAutuado" : "Visualizar", new { id });
            }

            LimparDadosSessao();
            apresentarRecursoViewModel.UsuarioLogado = UsuarioLogado;
            apresentarRecursoViewModel.ConfigurarParaApresentarRecurso();
            return View("~/Views/Processo/AutoInfracao/ApresentarRecurso/ApresentarRecurso.cshtml", apresentarRecursoViewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("ApresentarRecurso", _controller)]
        public ActionResult ApresentarRecurso(ApresentarRecursoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.Anexos = AnexosApresentarRecurso;
            viewModel.ArtsRrts = ArtsRrts;
            viewModel = CarregarAnexosART(viewModel);

            viewModel = _processoAutoInfracaoApp.ApresentarRecurso(viewModel, WebConfig.NomeDoBancoArquivoAtivo, WebConfig.EnderecoDaAplicacao, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                LimparDadosSessao();
                return RedirectToAction(UsuarioLogado.EhEmpresaSistema || UsuarioLogado.EhProfissionalSistema ? "VisualizarAutuado" : "Visualizar", new { id = viewModel.ProcessoAutoInfracaoID, abaAtiva = EAbaVisualizarProcessoAutoInfracao.Recurso });
            }

            viewModel.UsuarioLogado = UsuarioLogado;
            return View("~/Views/Processo/AutoInfracao/ApresentarRecurso/ApresentarRecurso.cshtml", viewModel);
        }

        [AllowAnonymous]
        public ActionResult ApresentarRecursoExterno(int id, InformarNumeroProtocoloProcessoAIViewModel viewModel)
        {
            var apresentarRecursoViewModel = _processoAutoInfracaoApp.ObterParaApresentarRecurso(viewModel.NumeroProtocolo, viewModel.CpfCnpj, null);
            if (!apresentarRecursoViewModel.EhValido)
            {
                EmiteMensagem(apresentarRecursoViewModel.ObterMensagens());
                return RedirectToAction("InformarNumeroProtocoloAI", "ConsultaPublica");
            }

            LimparDadosSessao();
            apresentarRecursoViewModel.UsuarioLogado = null;
            apresentarRecursoViewModel.ConfigurarParaApresentarRecurso();
            return View("~/Views/Processo/AutoInfracao/ApresentarRecurso/ApresentarRecursoExterno.cshtml", apresentarRecursoViewModel);
        }

        [HttpPost, ValidateInput(false), AllowAnonymous]
        public ActionResult ApresentarRecursoExterno(ApresentarRecursoProcessoAIViewModel viewModel)
        {
            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.Anexos = AnexosApresentarRecurso;
            viewModel.ArtsRrts = ArtsRrts;
            viewModel = CarregarAnexosART(viewModel);

            viewModel = _processoAutoInfracaoApp.ApresentarRecurso(viewModel, WebConfig.NomeDoBancoArquivoAtivo, WebConfig.EnderecoDaAplicacao, null);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                LimparDadosSessao();
                return RedirectToAction("InformarNumeroProtocoloAI", "ConsultaPublica");
            }

            viewModel.UsuarioLogado = null;
            return View("~/Views/Processo/AutoInfracao/ApresentarRecurso/ApresentarRecursoExterno.cshtml", viewModel);
        }

        [AllowAnonymous]
        public JsonResult UploadAnexoApresentarRecurso()
        {
            var anexoID = 0;
            try
            {
                if (Request.Files?.Count == 0) return Json(new { status = "Erro", error = "Nenhum arquivo informado!" }, JsonRequestBehavior.AllowGet);

                var arquivo = Request.Files[0];

                if (arquivo != null && arquivo.ContentLength > 0)
                {
                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }

                        var nomes = arquivo.FileName.Split('\\');
                        var anexo = new NovoAnexoViewModel
                        {
                            AnexoID = AnexosApresentarRecurso.Count + 1,
                            NomeArquivo = nomes.Last(),
                            Arquivo = memoryStream.ToArray()
                        };
                        AnexosApresentarRecurso.Add(anexo);
                        anexoID = anexo.AnexoID;
                    }
                }
            }
            catch
            {
                return Json(new { status = "Erro", error = "Não foi possível fazer upload do anexo!" }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { id = anexoID, status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult RemoverAnexoApresentarRecurso(int id)
        {
            AnexosApresentarRecurso.Remove(AnexosApresentarRecurso.FirstOrDefault(a => a.AnexoID == id));
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult ImagemOuPdf(int id)
        {
            if (id == 0) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var anexo = AnexosApresentarRecurso.FirstOrDefault(x => x.AnexoID == id);
            if (anexo?.Arquivo == null) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var ms = new MemoryStream(anexo.Arquivo);
            if (anexo.EhPdf) return File(ms.ToArray(), "application/pdf");

            var wi = new WebImage(anexo.Arquivo);
            return File(wi.GetBytes(), wi.ImageFormat);
        }

        private ApresentarRecursoProcessoAIViewModel CarregarAnexosART(ApresentarRecursoProcessoAIViewModel viewModel)
        {
            foreach (var numero in viewModel.ArtsRrts.Select(x => x.Numero))
            {
                _artApp.ObterPorNumero(numero);
                if (_artApp.Entidade == null) continue;

                try
                {
                    var pdf = new EmitirRelatorio(_artApp.EmitirRelatorioArt(_artApp.Entidade.ArtID, WebConfig.EnderecoDaAplicacao)).ObtemRelatorioBinario();
                    var anexo = new NovoAnexoViewModel
                    {
                        AnexoID = viewModel.Anexos.Count + 1,
                        NomeArquivo = $"ART {numero}.pdf",
                        Arquivo = pdf
                    };
                    viewModel.Anexos.Add(anexo);
                }
                catch
                {
                    // ignored
                }
            }

            return viewModel;
        }
        private void LimparDadosSessao()
        {
            AnexosApresentarRecurso = null;
            ArtsRrts = null;
        }
        private List<NovoAnexoViewModel> AnexosApresentarRecurso
        {
            get
            {
                var lista = Session["AnexosApresentarRecursoProcessoAI"] as List<NovoAnexoViewModel>;
                if (lista == null)
                {
                    lista = new List<NovoAnexoViewModel>();
                    Session["AnexosApresentarRecursoProcessoAI"] = lista;
                }

                return lista;
            }
            set { Session["AnexosApresentarRecursoProcessoAI"] = value; }
        }
    }
}