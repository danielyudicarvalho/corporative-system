namespace MVC.Controllers.Reuniao.Convocacao.Convocado
{
    using System.IO;
    using System.Linq;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using System;
    using System.Web.Mvc;
    using Application.ViewModel.Reuniao.Convocacao.Convocado;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    public partial class ReuniaoConvocadoController 
    {
        [AllowAnonymous]
        public ActionResult VisualizarExterno(Guid id)
        {
            if (UsuarioEstaLogado) return RedirectToAction("Visualizar", new {id});

            var viewModel = reuniaoConvocadoApp.ObterPorID(id);

            if(viewModel == null || viewModel.PossuiUsuario) return RedirectToAction("UsuarioNaoEstaLogado");

            if (viewModel.DataLeitura == null)
                viewModel = reuniaoConvocadoApp.RegistrarLeitura(id, new UsuarioLogado(EUsuario.SISTEMA));

            return View("~/Views/Reuniao/Convocacao/Convocado/VisualizarExterno/Visualizar.cshtml", viewModel);
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult JustificarAusenciaExterno(JustificarAusenciaReuniaoConvocacaoViewModel viewModel)
        {
            if (UsuarioEstaLogado) return RedirectToAction("Visualizar", new { id = viewModel.Id });

            viewModel.Anexo = anexo;
            reuniaoConvocadoApp.RegistrarAusencia(viewModel, WebConfig.NomeDoBancoArquivoAtivo, new UsuarioLogado(EUsuario.SISTEMA));

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(),true);

            var viewModelVisualizar = reuniaoConvocadoApp.ObterPorID(viewModel.Id);

            return PartialView("~/Views/Reuniao/Convocacao/Convocado/VisualizarExterno/_Visualizar.cshtml", viewModelVisualizar);
        }


        [HttpGet]
        [AllowAnonymous]
        public ActionResult ConfirmarPresencaExterno(Guid id)
        {
            if (UsuarioEstaLogado) return RedirectToAction("Visualizar", new { id });

            var  viewModel =  reuniaoConvocadoApp.RegistrarPresensa(id, new UsuarioLogado(EUsuario.SISTEMA));

            EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/Reuniao/Convocacao/Convocado/VisualizarExterno/_Visualizar.cshtml", viewModel);
        }

        [HttpPost]
        [AllowAnonymous]
        public virtual JsonResult UploadExterno()
        {
            var arquivos = Request.Files;
            if (arquivos != null && arquivos.Count > 0)
            {
                var arquivo = arquivos[0];
                if (arquivo != null)
                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }
                        var nomes = arquivo.FileName.Split('\\');
                        anexo = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() };
                    }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }
    }
}