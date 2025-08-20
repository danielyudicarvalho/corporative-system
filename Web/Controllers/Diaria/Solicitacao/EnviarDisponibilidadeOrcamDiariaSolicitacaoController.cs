namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Diaria.Solicitacao.DisponibilidadeOrcam;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("EnviarDisponibilidadeOrcamentaria", Controller)]
        public ActionResult EnviarDisponibilidadeOrcamentaria(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.ObterParaEnviarDisponibilidadeOrcamentaria(id);
            if (viewModel.EhValido)
            {
                AnexosEnviarDisponibilidadeOrcamentaria = null;
                return View("~/Views/Diaria/Solicitacao/DisponibilidadeOrcam/EnviarDisponibilidadeOrcam.cshtml", ConfigurarViewModelEnviarDisponibilidadeOrcamentaria(viewModel));
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("ConsultaGestaoFinanceiro");
        }

        [HttpPost, PermissaoAcesso("EnviarDisponibilidadeOrcamentaria", Controller)]
        public ActionResult EnviarDisponibilidadeOrcamentaria(EnviarDisponibilidadeOrcamDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexos = AnexosEnviarDisponibilidadeOrcamentaria;
            viewModel = _diariaSolicitacaoApp.EnviarDisponibilidadeOrcamentaria(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Diaria/Solicitacao/DisponibilidadeOrcam/EnviarDisponibilidadeOrcam.cshtml", ConfigurarViewModelEnviarDisponibilidadeOrcamentaria(viewModel));

            AnexosEnviarDisponibilidadeOrcamentaria = null;
            return RedirectToAction("ConsultaGestaoFinanceiro");
        }

        [PermissaoAcesso("EnviarDisponibilidadeOrcamentaria", Controller)]
        public JsonResult ObterUsuariosLotadosEmAreasAtivasSelect2(Select2Query param)
        {
            return Json(_usuarioApp.ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmailSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("EnviarDisponibilidadeOrcamentaria", Controller)]
        public virtual JsonResult UploadAnexoDisponibilidadeOrcamentaria()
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
                    NomeArquivo = nomes.Last(),
                    Arquivo = stream.ToArray(),
                    ArquivoID = Guid.NewGuid()
                };
                var viewModel = new EnviarDisponibilidadeOrcamDiariaViewModel { Anexos = AnexosEnviarDisponibilidadeOrcamentaria };
                viewModel.AdicionarAnexo(anexo);

                return Json(new { arquivoID = anexo.ArquivoID, status = "ok" }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissaoAcesso("EnviarDisponibilidadeOrcamentaria", Controller)]
        public virtual JsonResult RemoverAnexoDisponibilidadeOrcamentaria(Guid arquivoID)
        {
            var viewModel = new EnviarDisponibilidadeOrcamDiariaViewModel { Anexos = AnexosEnviarDisponibilidadeOrcamentaria };
            viewModel.RemoverAnexo(arquivoID);
            return !viewModel.EhValido ? Json(new { status = "erro", error = viewModel.ObterMensagensPorExtenso() }, JsonRequestBehavior.AllowGet) : Json(new { status = "ok" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("EnviarDisponibilidadeOrcamentaria", Controller)]
        public ActionResult DisponibilidadeOrcamentariaPdfPorArquivoID(Guid arquivoID)
        {
            var anexo = AnexosEnviarDisponibilidadeOrcamentaria.FirstOrDefault(a => a.ArquivoID == arquivoID);
            if (anexo?.Arquivo == null) return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var ms = new MemoryStream(anexo.Arquivo);
            return File(ms.ToArray(), "application/pdf");
        }

        [PermissaoAcesso("EnviarDisponibilidadeOrcamentaria", Controller)]
        public FileResult DownloadArquivoDisponibilidadeOrcamentaria(Guid arquivoID)
        {
            var anexo = AnexosEnviarDisponibilidadeOrcamentaria.FirstOrDefault(a => a.ArquivoID == arquivoID);
            if (anexo == null) return null;

            var fileDownloadName = anexo.NomeArquivo;
            var contentType = GetContentType(fileDownloadName);
            return contentType != null ? File(anexo.Arquivo, contentType, fileDownloadName) : File(anexo.Arquivo, anexo.NomeArquivo);
        }

        private List<NovoAnexoViewModel> AnexosEnviarDisponibilidadeOrcamentaria
        {
            get
            {
                var lista = Session["AnexosEnviarDisponibilidadeOrcamentaria"] as List<NovoAnexoViewModel>;
                if (lista == null)
                {
                    lista = new List<NovoAnexoViewModel>();
                    Session["AnexosEnviarDisponibilidadeOrcamentaria"] = lista;
                }

                return lista;
            }
            set { Session["AnexosEnviarDisponibilidadeOrcamentaria"] = value; }
        }
        private EnviarDisponibilidadeOrcamDiariaViewModel ConfigurarViewModelEnviarDisponibilidadeOrcamentaria(EnviarDisponibilidadeOrcamDiariaViewModel viewModel)
        {
            if (viewModel.UsuarioDeveAssinarID.HasValue)
                viewModel.Usuarios.Add(_usuarioApp.ObterPorID(viewModel.UsuarioDeveAssinarID.Value));

            viewModel.Motivos = _diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Rejeitar_disponibilidade_orçamentária);
            return viewModel;
        }
    }
}