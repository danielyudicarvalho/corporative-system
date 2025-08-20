namespace MVC.Controllers.Cadastro
{
    using Architecture;
    using System;
    using System.IO;
    using Application.ViewModel.Cadastro.Convenio;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro;
    using AutoMapper;
    using System.Linq;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using System.Collections.Generic;
    public class ConvenioController : BaseController
    {
        private const string controller = "Convenio";
        private readonly ConvenioBusiness business;
        private readonly IPessoaApplication pessoaApp;
        private readonly IEmpresaSistemaApplication empresaSistemaApp;

        public ConvenioController(IPessoaApplication pessoaApp, IEmpresaSistemaApplication empresaSistemaApp)
        {
            this.pessoaApp = pessoaApp;
            this.empresaSistemaApp = empresaSistemaApp;
            business = new ConvenioBusiness();
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Cadastro/Convenio/Index.cshtml", new PesquisaConvenioViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult PesquisaMnt(PesquisaConvenioViewModel viewModel)
        {
            ConfigurarPesquisa(ref viewModel);
            return PartialView("~/Views/Cadastro/Convenio/_ResultadoPesquisa.cshtml", viewModel);
        }

        private void ConfigurarPesquisa(ref PesquisaConvenioViewModel viewModel)
        {
            business.PaginaAtual = viewModel.PaginaAtual;
            business.Entidade = Mapper.Map<Convenio>(viewModel);
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Convenios = business.Convenios;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterPessoasSelect2Query(Select2Query param)
        {
            return Json(pessoaApp.ObterPessoasPorNomeCpfCnpjSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterEmpresaSelect2Query(Select2Query param)
        {
            return Json(empresaSistemaApp.ObterPorNomeOuCnpjOuNumeroRegistroOuNumeroVistoSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Cadastro/Convenio/Inserir.cshtml", new ConvenioViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(ConvenioViewModel viewModel)
        {
            if (UsuarioEstaLogado)
            {
                business.Entidade = Mapper.Map<Convenio>(viewModel);
                business.UsuarioLogado = UsuarioLogado;
                business.Entidade.Anexo = anexo;
                business.Inserir(WebConfig.NomeDoBancoArquivoAtivo);

                EmiteMensagem(business.ObterMensagens());

                if (business.EhValido)
                    return RedirectToAction("Index");
            }

            ConfiguraDrops(ref viewModel);

            return View("~/Views/Cadastro/Convenio/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Finalizar", controller)]
        public ActionResult Finalizar(int id)
        {
            business.Obter(id);
            var viewModel = new FinalizarConvenioViewModel { ConvenioID = id, Convenio = business.Entidade };

            return PartialView("~/Views/Cadastro/Convenio/_FinalizarModal.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Finalizar", controller)]
        public ActionResult Finalizar(FinalizarConvenioViewModel viewModel)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Convenio { ConvenioID = viewModel.ConvenioID };
            business.Finalizar(DateTime.Parse(viewModel.DataFinalizar));

            if (!business.EhValido)
                return AlertErro(business.ObterMensagens());

            var vw = new PesquisaConvenioViewModel { ConvenioID = viewModel.ConvenioID, PaginaAtual = 1 };
            ConfigurarPesquisa(ref vw);
            EmiteMensagem(business.ObterMensagens(), true);

            return PartialView("~/Views/Cadastro/Convenio/_ResultadoPesquisa.cshtml", vw);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            business.Obter(id);
            var viewModel = Mapper.Map<ConvenioViewModel>(business.Entidade);

         
            ConfiguraDrops(ref viewModel);


            return View("~/Views/Cadastro/Convenio/Inserir.cshtml", viewModel);
        }


        private void ConfiguraDrops(ref ConvenioViewModel viewModel)
        {
            if (viewModel.EmpresaContratadaID.HasValue)
            {
                var empe = empresaSistemaApp.ObterConvertendoEmViewModel(viewModel.EmpresaContratadaID.Value);
                if (empe != null)
                {
                    var item = new SelectListItem {Text = empe.Nome, Value = empe.PessoaID.ToString()};
                    viewModel.Empresas = new List<SelectListItem> {item};
                }
            }

            if (viewModel.PessoaID.HasValue)
            {
                var pessoaView = pessoaApp.ObterPorID(viewModel.PessoaID.Value);
                if (pessoaView != null)
                {
                    var item = new SelectListItem { Text = pessoaView.Nome, Value = pessoaView.PessoaID.ToString() };
                    viewModel.Pessoas = new List<SelectListItem> {item};
                }
            }
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(ConvenioViewModel viewModel)
        {
            if (UsuarioEstaLogado)
            {
                business.Entidade = Mapper.Map<Convenio>(viewModel);
                business.UsuarioLogado = UsuarioLogado;
                business.Entidade.Anexo = anexo;
                business.Editar(WebConfig.NomeDoBancoArquivoAtivo);

                EmiteMensagem(business.ObterMensagens());

                if (business.EhValido)
                    return RedirectToAction("Index");
            }

            ConfiguraDrops(ref viewModel);

            return View("~/Views/Cadastro/Convenio/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(PesquisaConvenioViewModel viewModel)
        {
            if (UsuarioEstaLogado)
            {
                business.Entidade = Mapper.Map<Convenio>(viewModel);
                business.UsuarioLogado = UsuarioLogado;
                business.Cancelar();
                EmiteMensagem(business.ObterMensagens());
                ConfigurarPesquisa(ref viewModel);

            }
            return PartialView("~/Views/Cadastro/Convenio/_ResultadoPesquisa.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult Upload()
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
                        anexo = (new Anexo { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() });
                    }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult RemoverAnexos()
        {
            anexo = null;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        private Anexo anexo
        {
            get
            {
                var anx = TempData["AnexoRestricao"];
                return (anx != null ? (Anexo)TempData["AnexoRestricao"] : null);
            }
            set { TempData["AnexoRestricao"] = value; }
        }
    }
}