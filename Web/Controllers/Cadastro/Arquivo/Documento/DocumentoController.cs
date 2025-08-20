namespace MVC.Controllers.Cadastro.Arquivo.Documento
{
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.Interfaces.Modules.Cadastro.Arquivo.Documento;
    using Application.Interfaces.Modules.Cadastro.Arquivo.Documento.Manutencao;
    using Application.ViewModel.Cadastro.Arquivo.Documento;
    using Application.ViewModel.Cadastro.Arquivo.Documento.Manutencao;
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public partial class DocumentoController : BaseController
    {
        private const string controller = "Documento";
        private readonly IConsultaDocumentoApplication _consultaDocumentoApp;
        private readonly IDocumentoApplication _documentoApp;
        private readonly IServicoApplication _servicoApp;
        private readonly IAreaApplication _areaApp;

        public DocumentoController(IConsultaDocumentoApplication consultaDocumentoApp, IDocumentoApplication documentoApp, IServicoApplication servicoApp, IAreaApplication areaApp)
        {
            _consultaDocumentoApp = consultaDocumentoApp;
            _documentoApp = documentoApp;
            _servicoApp = servicoApp;
            _areaApp = areaApp;
        }

        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(ConsultaDocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _documentoApp.Cancelar(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Cadastro/Arquivo/Documento/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [HttpPost, PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(ConsultaDocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _documentoApp.Ativar(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Cadastro/Arquivo/Documento/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        //[HttpPost, PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _documentoApp.ObterPorID(id);
            if (viewModel == null) return RedirectToAction("Index");

            return View("~/Views/Cadastro/Arquivo/Documento/Visualizar.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Metadados = null;
            return View("~/Views/Cadastro/Arquivo/Documento/Inserir.cshtml", new DocumentoViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(DocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Metadados = Metadados;
            _documentoApp.Inserir(viewModel, UsuarioLogado);
            EmiteMensagem(_documentoApp.Entidade.ObterMensagens());

            if (!_documentoApp.Entidade.EhValido)
            {
                Metadados = viewModel.Metadados;
                return View("~/Views/Cadastro/Arquivo/Documento/Inserir.cshtml", viewModel);
            }

            Metadados = null;
            return RedirectToAction("VincularServico", new { id = _documentoApp.Entidade.DocumentoID });
        }

        [HttpGet, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _documentoApp.ObterPendente(id);
            if (viewModel == null) return RedirectToAction("Index");

            Metadados = viewModel.Metadados;

            return View("~/Views/Cadastro/Arquivo/Documento/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(DocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Metadados = Metadados;
            _documentoApp.Editar(viewModel, UsuarioLogado);
            EmiteMensagem(_documentoApp.Entidade.ObterMensagens());

            if (!_documentoApp.Entidade.EhValido)
            {
                Metadados = viewModel.Metadados;
                return View("~/Views/Cadastro/Arquivo/Documento/Inserir.cshtml", viewModel);
            }

            Metadados = null;
            return RedirectToAction("VincularServico", new { id = _documentoApp.Entidade.DocumentoID });
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarMetadado(MetadadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var lista = viewModel.Adicionar(Metadados);
            Metadados = lista;

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Cadastro/Arquivo/Documento/Metadado/_Metadados.cshtml", lista);
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverMetadado(string descricao, ETipoMetadado tipo)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new MetadadoViewModel();
            var lista = viewModel.Remover(Metadados, descricao, tipo);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            Metadados = lista;
            return PartialView("~/Views/Cadastro/Arquivo/Documento/Metadado/_Metadados.cshtml", lista);
        }

        private List<MetadadoViewModel> Metadados
        {
            get
            {
                var temp = TempData["Metadados"] as List<MetadadoViewModel> ?? new List<MetadadoViewModel>();
                return temp;
            }

            set { TempData["Metadados"] = value; }
        }
    }
}