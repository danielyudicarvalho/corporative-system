namespace MVC.Controllers
{
    using Application.Interfaces.Modules.Tarefa;
    using Architecture;
    using Commons.Util;
    using Domain.Architecture;
    using iTextSharp.text.pdf;
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Web.Mvc;

    public class SharedController : BaseController
    {
        private readonly ITarefaApplication tarefaApp;

        public SharedController(ITarefaApplication tarefaApp)
        {
            this.tarefaApp = tarefaApp;
        }

        [AllowAnonymous]
        public EmitirRelatorio ImprimirRelatorio()
        {
            return new EmitirRelatorio(RelatorioDaSessao);
        }

        [AllowAnonymous]
        public FileContentResult ImprimirImagem()
        {
            //var file = ImagemDaSessao;
            //ImagemDaSessao = null;
            //ImagemDaSessaoArquivoID = Guid.Empty;
            return null;
        }

        [AllowAnonymous]
        public FileContentResult ImprimirPdf()
        {
            var file = PdfDaSessao;
            return file;
        }

        [AllowAnonymous]
        public CaptchaResult ObterCaptcha()
        {
            var captchaText = Captcha.GenerateRandomCode();
            AdicionarCaptcha(captchaText);
            return new CaptchaResult(captchaText);
        }

        [AllowAnonymous]
        public FileResult ObterCodigoBarrasCode128(string valor)
        {
            var code128 = new Barcode128 { CodeType = Barcode.CODE128, ChecksumText = true, GenerateChecksum = true, Code = valor };
            var imagem = new Bitmap(code128.CreateDrawingImage(Color.Black, Color.White));

            using (var stream = new MemoryStream())
            {
                imagem.Save(stream, ImageFormat.Gif);
                return File(stream.GetBuffer(), "image/gif");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public PartialViewResult Notificacao()
        {
            Notificacao notificacao = null;
            if (UsuarioEstaLogado)
            {
                if (UsuarioLogado.EhFuncionarioDoCrea && UsuarioLogado.TemPermissao("Index", "Tarefa"))
                {
                    notificacao = new Notificacao
                    {
                        QuantidadeArea = tarefaApp.QuantidadeOcorrenciaPendenteArea(UsuarioLogado.UsuarioID),
                        QuantidadeUsuario = tarefaApp.QuantidadeOcorrenciaPendenteUsuario(UsuarioLogado.UsuarioID),
                        QuantidadeSolicitacaoConcluidaUsuario = tarefaApp.QuantidadeSolicitacaoConcluidaUsuario(UsuarioLogado.UsuarioID)
                    };
                    UsuarioLogado.TempoNotificacao = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
                    UsuarioLogado.Notificacao = notificacao;
                }
                else
                    UsuarioLogado.Notificacao = null;
            }

            return PartialView("_Notificacao", UsuarioEstaLogado ? UsuarioLogado.Notificacao : notificacao);
        }

        [ChildActionOnly]
        public PartialViewResult NotificacaoBootstrap5()
        {
            Notificacao notificacao = null;
            if (UsuarioEstaLogado)
            {
                if (UsuarioLogado.EhFuncionarioDoCrea && UsuarioLogado.TemPermissao("Index", "Tarefa"))
                {
                    notificacao = new Notificacao
                    {
                        QuantidadeArea = tarefaApp.QuantidadeOcorrenciaPendenteArea(UsuarioLogado.UsuarioID),
                        QuantidadeUsuario = tarefaApp.QuantidadeOcorrenciaPendenteUsuario(UsuarioLogado.UsuarioID),
                        QuantidadeSolicitacaoConcluidaUsuario = tarefaApp.QuantidadeSolicitacaoConcluidaUsuario(UsuarioLogado.UsuarioID)
                    };
                    UsuarioLogado.TempoNotificacao = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
                    UsuarioLogado.Notificacao = notificacao;
                }
                else
                    UsuarioLogado.Notificacao = null;
            }

            return PartialView("_NotificacaoBootstrap5", UsuarioEstaLogado ? UsuarioLogado.Notificacao : notificacao);
        }
    }
}