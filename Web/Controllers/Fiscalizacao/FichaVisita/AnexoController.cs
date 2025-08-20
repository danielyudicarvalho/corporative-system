namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using Business.Logic.Fiscalizacao.FichaVisita;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System.Collections.Generic;
    using System.IO;
    using System.Web.Mvc;

    public partial class FichaVisitaController
    {
        private AnexoFichaVisitaBusiness _anexoFichaVisitaBusiness;
        private AnexoFichaVisitaBusiness anexoFichaVisitaBusiness => _anexoFichaVisitaBusiness ?? (_anexoFichaVisitaBusiness = new AnexoFichaVisitaBusiness());

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Anexo(int id)
        {
            if (!anexoFichaVisitaBusiness.PodeEditar(id))
            {
                EmiteMensagem(anexoFichaVisitaBusiness.ObterMensagens());
                return RedirectToAction("Index");
            }

            anexoFichaVisitaBusiness.CarregarAnexos();
            return View("~/Views/Fiscalizacao/FichaVisita/Anexo/Anexo.cshtml", ConfiguraAnexoViewModel(id, anexoFichaVisitaBusiness.Entidade.Anexos));
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult UploadAnexo(AnexoFichaVisitaViewModel vm)
        {
            anexoFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            if (!anexoFichaVisitaBusiness.PodeEditar(vm.FichaVisitaID)) return View("~/Views/Fiscalizacao/FichaVisita/Anexo/_Anexos.cshtml", vm);

            if (Request.Files?.Count > 0)
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var arquivo = Request.Files[i];
                    if (arquivo == null || arquivo.ContentLength <= 0) continue;

                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }
                        anexoFichaVisitaBusiness.InformarAnexo(arquivo.FileName, memoryStream.ToArray());
                    }
                }
            }

            anexoFichaVisitaBusiness.AdicionarAnexo(WebConfig.NomeDoBancoArquivoAtivo);
            EmiteMensagem(anexoFichaVisitaBusiness.ObterMensagens());
            vm.AnexoViewModel = ConfiguraAnexoViewModel(vm.FichaVisitaID, anexoFichaVisitaBusiness.Entidade.Anexos).AnexoViewModel;
            return View("~/Views/Fiscalizacao/FichaVisita/Anexo/_Anexos.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult RemoverAnexo(AnexoFichaVisitaViewModel vm)
        {
            anexoFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            if (!anexoFichaVisitaBusiness.PodeEditar(vm.ChavePrimariaTabela)) return View("~/Views/Fiscalizacao/FichaVisita/Anexo/_Anexos.cshtml", vm);

            anexoFichaVisitaBusiness.RemoverAnexo(vm.ArquivoID);
            EmiteMensagem(anexoFichaVisitaBusiness.ObterMensagens());
            vm.AnexoViewModel = ConfiguraAnexoViewModel(vm.ChavePrimariaTabela, anexoFichaVisitaBusiness.Entidade.Anexos).AnexoViewModel;
            return View("~/Views/Fiscalizacao/FichaVisita/Anexo/_Anexos.cshtml", vm);
        }

        private AnexoFichaVisitaViewModel ConfiguraAnexoViewModel(int fichaID, List<Anexo> anexos)
        {
            return new AnexoFichaVisitaViewModel
            {
                FichaVisitaID = fichaID,
                AnexoViewModel = new AnexoViewModel
                {
                    Anexos = anexos,
                    UsuarioLogado = UsuarioLogado,
                    ControllerRemoverAnexo = _controller,
                    ActionRemoverAnexo = "RemoverAnexo"
                }
            };
        }
    }
}