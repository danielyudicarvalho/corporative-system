using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.Administracao.Versao;
using Business.Logic.Administracao;
using Domain.Logic.Entities.Administracao;
using MVC.Architecture;
using AutoMapper;
using Domain.Logic.Entities.Cadastro.Arquivo;

namespace MVC.Controllers.Administracao
{
    public class VersaoController : BaseController
    {
        private readonly VersaoBusiness business;
        private const string controller = "Versao";
        public VersaoController()
        {
            business = new VersaoBusiness();
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            var viewModel = new PesquisaVersaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            return View("~/Views/Administracao/Versao/Index.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult PesquisarVersao(PesquisaVersaoViewModel viewModel)
        {
            business.Entidade = Mapper.Map<Versao>(viewModel);
            business.PaginaAtual = viewModel.PaginaAtual;
            business.UsuarioLogado = UsuarioLogado;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Versoes = Mapper.Map<IEnumerable<VisualizarVersaoViewModel>>(business.Versoes);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Administracao/Versao/_ResultadoPesquisaVersaoMnt.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            var viewModel = Mapper.Map<VersaoViewModel>(business.Obter(id));

            return View("~/Views/Administracao/Versao/Inserir.cshtml", viewModel);
        }


        [HttpGet]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Administracao/Versao/Inserir.cshtml", new VersaoViewModel());
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(VersaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("Login", "Autenticacao");
            
            business.Entidade = Mapper.Map<Versao>(viewModel);
            business.Entidade.Anexo = anexo;
            business.UsuarioLogado = UsuarioLogado;
            business.InserirEditar(WebConfig.NomeDoBancoArquivoAtivo);
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");

            return View("~/Views/Administracao/Versao/Inserir.cshtml", viewModel);
        }


        public ActionResult Situacao(int id, PesquisaVersaoViewModel viewModel)
        {
            business.Entidade = Mapper.Map<Versao>(viewModel);
            business.Entidade.VersaoID = id;
            business.UsuarioLogado = UsuarioLogado;
            business.PaginaAtual = viewModel.PaginaAtual;
            business.AtivaInativa();
            business.ConsultarPaginacao();
            EmiteMensagem(business.ObterMensagens(),true);
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Versoes = Mapper.Map<IEnumerable<VisualizarVersaoViewModel>>(business.Versoes);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Administracao/Versao/_ResultadoPesquisaVersaoMnt.cshtml", viewModel);
        }


        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(int id)
        {
            var viewModel = Mapper.Map<VisualizarVersaoViewModel>(business.Obter(id));
            return View("~/Views/Administracao/Versao/Visualizar.cshtml", viewModel);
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
        
        private Anexo anexo
        {
            get
            {
                var anx = TempData["AnexoVersao"];
                return (anx != null ? (Anexo)TempData["AnexoVersao"] : null);
            }
            set { TempData["AnexoVersao"] = value; }
        }

    }
}