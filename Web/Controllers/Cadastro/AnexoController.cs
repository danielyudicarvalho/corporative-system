namespace MVC.Controllers.Cadastro
{
    using Application.ViewModel.Relatorios;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Architecture;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;
    using System.Drawing;
    using System.IO;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;

    public class AnexoController : BaseController
    {
        private readonly IAnexoApplication _anexoApp;

        public AnexoController(IAnexoApplication anexoApp)
        {
            _anexoApp = anexoApp;
        }

        [AllowAnonymous]
        public FileResult Download(int chavePrimaria, string nomeClass)
        {
            var arquivo = _anexoApp.ObterAtivoPorChaveENomeTabela(chavePrimaria, nomeClass);
            if (arquivo == null) return null;

            var fileDownloadName = arquivo.NomeArquivo;
            var contentType = GetContentType(fileDownloadName);
            return contentType != null ? File(arquivo.Arquivo, contentType, fileDownloadName) : File(arquivo.Arquivo, arquivo.NomeArquivo);
        }

        [AllowAnonymous]
        public FileResult DownloadArquivo(Guid arquivoID)
        {
            var arquivo = _anexoApp.ObterPorArquivoID(arquivoID);
            if (arquivo?.Arquivo == null) return null;

            var fileDownloadName = arquivo.NomeArquivo;
            var contentType = GetContentType(fileDownloadName);
            return contentType != null ? File(arquivo.Arquivo, contentType, fileDownloadName) : File(arquivo.Arquivo, arquivo.NomeArquivo);
        }

        public void RotacionarImagem(Guid id, int graus)
        {
            if (id == Guid.Empty || graus == 0) return;

            var anexo = _anexoApp.ObterPorArquivoID(id);

            if (anexo == null) return;

            var img = ByteArrayParaImagem(anexo.Arquivo);
            img.RotateFlip(GetFlipType(graus));
            anexo.Arquivo = ImagemParaByteArray(img);

            if (anexo.Miniatura != null)
            {
                var miniatura = ByteArrayParaImagem(anexo.Miniatura);
                miniatura.RotateFlip(GetFlipType(graus));
                anexo.Miniatura = ImagemParaByteArray(miniatura);
            }

            _anexoApp.Editar(anexo, UsuarioLogado);
        }

        [AllowAnonymous]
        public ActionResult Imagem(Guid id)
        {
            if (id == Guid.Empty) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var anexo = _anexoApp.ObterPorArquivoID(id);

            if (anexo?.Arquivo == null) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var ms = new WebImage(anexo.Arquivo);
            return File(ms.GetBytes(), ms.ImageFormat);
        }

        [AllowAnonymous]
        public ActionResult ImagemMiniatura(Guid arquivoID)
        {
            var anexo = _anexoApp.ObterPorArquivoID(arquivoID);
            if (anexo?.Arquivo == null) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var ms = new WebImage(anexo.Miniatura ?? anexo.Arquivo);
            return File(ms.GetBytes(), ms.ImageFormat);
        }

        [AllowAnonymous]
        public ActionResult ImagemOuPdfPorArquivoID(Guid arquivoID)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao,Url.Action("ImpressaoImagemOuPdfPorArquivoID", new { arquivoID = arquivoID })));
        }

        [AllowAnonymous]
        public ActionResult ImpressaoImagemOuPdfPorArquivoID(Guid arquivoID)
        {
            var anexo = _anexoApp.ObterPorArquivoID(arquivoID);

            if (anexo?.Arquivo == null)
                return ObterImagemInexistente();

            if (anexo.EhPdf)
            {
                var ms = new MemoryStream(anexo.Arquivo);
                return File(ms.ToArray(), "application/pdf");
            }

            if (anexo.ObterTipoExtensaoDocumento() == ETipoExtensaoDocumento.IMAGEM)
            {
                var wi = new WebImage(anexo.Arquivo);
                return File(wi.GetBytes(), wi.ImageFormat);
            }

            if (anexo.ObterTipoExtensaoDocumento() == ETipoExtensaoDocumento.TEXTO)
            {
                var ms = new MemoryStream(anexo.Arquivo.TextoParaPdf());
                return File(ms.ToArray(), "application/pdf");
            }

            return ObterImagemInexistente();
        }

        [AllowAnonymous]
        public ActionResult PdfPorArquivoID(Guid arquivoID)
        {
            var anexo = _anexoApp.ObterPorArquivoID(arquivoID);
            if (anexo?.Arquivo == null) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var ms = new MemoryStream(anexo.Arquivo);
            return File(ms.ToArray(), "application/pdf");
        }

        [HttpPost]
        public ActionResult RemoverAnexo(Anexo anexo)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("Login", "Autenticacao");

            _anexoApp.Cancelar(anexo.ArquivoID, UsuarioLogado);
            EmiteMensagem(_anexoApp.Entidade.ObterMensagens());

            return View("~/Views/Cadastro/Componentes/Anexo/_ItensAnexos.cshtml", new AnexoViewModel { Anexos = _anexoApp.ObterAtivosPorChaveENomeTabela(anexo.ChavePrimariaTabela, anexo.NomeTabela).ToList(), UsuarioLogado = UsuarioLogado });
        }

        private Image ByteArrayParaImagem(byte[] byteArray)
        {
            var ms = new MemoryStream(byteArray);
            var img = Image.FromStream(ms);
            return img;
        }
        private byte[] ImagemParaByteArray(Image imagem)
        {
            var ms = new MemoryStream();
            imagem.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            return ms.ToArray();
        }
        private RotateFlipType GetFlipType(int graus)
        {
            if (graus == 90)
                return RotateFlipType.Rotate90FlipNone;

            if (graus == 180)
                return RotateFlipType.Rotate180FlipNone;

            if (graus == 270)
                return RotateFlipType.Rotate270FlipNone;

            return RotateFlipType.RotateNoneFlipNone;
        }
    }
}