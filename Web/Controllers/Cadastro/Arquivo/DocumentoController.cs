namespace MVC.Controllers.Cadastro.Arquivo.Documento
{
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.Arquivo.Documento;
    using Application.Interfaces.Modules.Cadastro.Arquivo.Documento.Manutencao;
    using Application.ViewModel.Cadastro.Arquivo.Documento.Manutencao;
    using System.Collections.Generic;
    using System.Linq;
    using Application.Interfaces.Modules.Administracao;
    using Application.ViewModel.Cadastro.Arquivo.Documento;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;

    public partial class DocumentoController : BaseController
    {
        private const string controller = "Documento";
        private readonly IConsultaDocumentoApplication _consultaDocumentoApp;
        private readonly IDocumentoApplication _documentoApp;

        public DocumentoController(IConsultaDocumentoApplication consultaDocumentoApp, IDocumentoApplication documentoApp, IServicoApplication servicoApp, IAreaApplication areaApp)
        {
            _consultaDocumentoApp = consultaDocumentoApp;
            _documentoApp = documentoApp;
            _servicoApp = servicoApp;
            _areaApp = areaApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaDocumentoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            return View("~/Views/Cadastro/Arquivo/Documento/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaProcessoPaginacao(ConsultaDocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);

            return PartialView("~/Views/Cadastro/Arquivo/Documento/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(ConsultaDocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            viewModel = _documentoApp.Cancelar(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            Consulta(ref viewModel);
            return PartialView("~/Views/Cadastro/Arquivo/Documento/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            metadados = null;

            return View("~/Views/Cadastro/Arquivo/Documento/Inserir.cshtml", new DocumentoViewModel());
        }

        [HttpPost]
        public ActionResult Inserir(DocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Metadados = metadados;
            _documentoApp.NovoDocumento(viewModel, UsuarioLogado);
            EmiteMensagem(_documentoApp.Entidade.ObterMensagens());

            if (!_documentoApp.Entidade.EhValido)
            {
                metadados = viewModel.Metadados;
                return View("~/Views/Cadastro/Arquivo/Documento/Inserir.cshtml", viewModel);
            }

            metadados = null;
            return RedirectToAction("Index");
        }


        [HttpPost]
        public ActionResult AdicionarMetadado(MetadadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var lista = metadados;

            if (lista.Any(x =>
                x.Descricao == viewModel.Descricao && x.TipoMetaDadoValorID == viewModel.TipoMetaDadoValorID))
            {
                metadados = lista;
                return new ErrorResult($"Metadados {viewModel.Descricao} já foi adicionado no documento!");
            }

            lista.Add(viewModel);
            AdicionarMensagem("Metadado adicionado com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem(true);

            metadados = lista;

            return PartialView("~/Views/Cadastro/Arquivo/Documento/Metadado/_Metadados.cshtml", lista);
        }

        [HttpGet]
        public ActionResult RemoverMetadado(string descricao, ETipoMetadado tipo)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var lista = metadados;

            lista.Remove(lista.FirstOrDefault(x => x.Descricao == descricao && x.TipoMetaDadoValorID == tipo));

            AdicionarMensagem("Metadado removido com sucesso!", ETipoMensagem.SUCESSO);

            EmiteMensagem(true);

            metadados = lista;

            return PartialView("~/Views/Cadastro/Arquivo/Documento/Metadado/_Metadados.cshtml", lista);
        }

        private List<MetadadoViewModel> metadados
        {
            get
            {
                var temp = TempData["Metadados"] as List<MetadadoViewModel> ?? new List<MetadadoViewModel>();
                return temp;
            }

            set { TempData["Metadados"] = value; }
        }

        private void Consulta(ref ConsultaDocumentoViewModel viewModel)
        {
            _consultaDocumentoApp.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaDocumentoApp.ConsultarPaginacao(viewModel);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
        }
    }
}