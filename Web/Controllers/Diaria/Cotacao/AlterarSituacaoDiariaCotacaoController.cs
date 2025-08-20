namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Diaria.Cotacao.Situacao;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("AlterarSituacaoCotacaoPassagem", Controller)]
        public ActionResult AlterarSituacaoCotacaoPassagem(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            AnexosEmissaoPassagemCotacao = null;
            var viewModel = _cotacaoPassagemApp.ObterParaAlterarSituacao(id);
            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/Diaria/Cotacao/Situacao/Alterar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("AlterarSituacaoCotacaoPassagem", Controller)]
        public ActionResult AlterarSituacaoCotacaoPassagem(AlterarSituacaoCotacaoDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            viewModel.AdicionarAnexos(AnexosEmissaoPassagemCotacao);
            viewModel = _cotacaoPassagemApp.AlterarSituacao(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("VisualizarCotacao", new { id = viewModel.Id });

            viewModel.Motivos = _diariaMotivoApp.ObterPorTipoEValorID(ETipoDiariaMotivo.Altera_situação___Solicitação_de_Cotação_de_Passagem, (int)(viewModel.SituacaoValorID ?? 0)).Select(m => new SelectListItem { Text = m.text.ToString(), Value = m.id.ToString() }).ToList();
            viewModel.PassagensAtivas = _cotacaoPassagemApp.ObterParaAlterarSituacao(viewModel.Id)?.PassagensAtivas;
            return View("~/Views/Diaria/Cotacao/Situacao/Alterar.cshtml", viewModel);
        }

        [PermissaoAcesso("AlterarSituacaoCotacaoPassagem", Controller)]
        public JsonResult ObterMotivosPorSituacaoValorIDSelect2(int situacaoValorID)
        {
            return Json(_diariaMotivoApp.ObterPorTipoEValorID(ETipoDiariaMotivo.Altera_situação___Solicitação_de_Cotação_de_Passagem, situacaoValorID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AlterarSituacaoCotacaoPassagem", Controller)]
        public virtual JsonResult UploadAnexoEmissaoPassagemCotacao(int id)
        {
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
                var anexo = new NovoAnexoViewModel
                {
                    Identificador = id,
                    NomeArquivo = nomes.Last(),
                    Arquivo = stream.ToArray(),
                    ArquivoID = Guid.NewGuid()
                };
                AnexosEmissaoPassagemCotacao.Add(anexo);
                return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("AlterarSituacaoCotacaoPassagem", Controller)]
        public virtual JsonResult RemoverAnexoEmissaoPassagemCotacao(Guid arquivoID)
        {
            AnexosEmissaoPassagemCotacao.Remove(AnexosEmissaoPassagemCotacao.FirstOrDefault(a => a.ArquivoID == arquivoID));
            return Json(new { status = "ok" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AlterarSituacaoCotacaoPassagem", Controller)]
        public FileResult DownloadEmissaoPassagemCotacao(Guid arquivoID)
        {
            var anexo = AnexosEmissaoPassagemCotacao.FirstOrDefault(a => a.ArquivoID == arquivoID);
            if (anexo == null) return null;

            var fileDownloadName = anexo.NomeArquivo;
            var contentType = GetContentType(fileDownloadName);
            return contentType != null ? File(anexo.Arquivo, contentType, fileDownloadName) : File(anexo.Arquivo, anexo.NomeArquivo);
        }

        private List<NovoAnexoViewModel> AnexosEmissaoPassagemCotacao
        {
            get
            {
                var lista = Session["AnexosEmissaoPassagemCotacao"] as List<NovoAnexoViewModel>;
                if (lista == null)
                {
                    lista = new List<NovoAnexoViewModel>();
                    Session["AnexosEmissaoPassagemCotacao"] = lista;
                }

                return lista;
            }
            set { Session["AnexosEmissaoPassagemCotacao"] = value; }
        }
    }
}