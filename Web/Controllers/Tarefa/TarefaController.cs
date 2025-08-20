using Application.Interfaces.Modules.Administracao.Servico;
using Application.ViewModel.Relatorios;

namespace MVC.Controllers.Tarefa
{
    using AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Tarefa;
    using Application.Interfaces.Modules.Tarefa.Manutencao;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Tarefa;
    using Domain.Logic.ConstantTypes;
    using Architecture;

    [Authorize]
    public class TarefaController : BaseController
    {
        private const string controller = "Tarefa";
        private readonly IAreaApplication areaApp;
        private readonly ITarefaApplication tarefaApp;
        private readonly IServicoApplication servicoApp;
        private readonly IConsultaMinhasTarefasApplication consultaApp;

        public TarefaController(IAreaApplication areaApp, ITarefaApplication tarefaApp, IServicoApplication servicoApp, IConsultaMinhasTarefasApplication consultaApp)
        {
            this.areaApp = areaApp;
            this.tarefaApp = tarefaApp;
            this.servicoApp = servicoApp;
            this.consultaApp = consultaApp;
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            var viewModel = new PesquisaTarefaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };
            var valor = Request.QueryString["m"];
            viewModel.PesquisaRedirecionada = !string.IsNullOrWhiteSpace(valor) && valor == "s";
            if (viewModel.PesquisaRedirecionada) viewModel.SituacaoValorID = ESituacaoPesquisaTarefa.ENCERRADA;

            return View("~/Views/Tarefa/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult PesquisaTarefa(PesquisaTarefaViewModel viewModel)
        {
            return Consulta(viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, PesquisaTarefaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return Consulta(viewModel);

            var viewCancelamento = tarefaApp.Cancelar(id, UsuarioLogado);

            EmiteMensagem(viewCancelamento.ObterMensagens());

            return Consulta(viewModel);
        }

        [HttpGet, PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            var viewModel = tarefaApp.ObterParaVisualizarPeloInteressado(id, UsuarioLogado);

            if (viewModel.EhValido) return View("~/Views/Tarefa/Visualizar.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            Anexos = null;
            var viewModel = new TarefaViewModel { DataAbertura = DateTime.Today, AreasOrigem = areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID) };
            return View("~/Views/Tarefa/Inserir.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(TarefaViewModel viewModel)
        {

            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel.Anexos = Anexos;
            tarefaApp.Inserir(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            viewModel.AreasOrigem = areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID);
            if (viewModel.AreaOrigemID.HasValue)
                viewModel.AreasDestino = Mapper.Map<List<SelectListItem>>(areaApp.ObterDestinosTarefaPorAreaID(viewModel.AreaOrigemID.Value));

            if (viewModel.AreaDestinoID.HasValue)
                viewModel.Servicos = Mapper.Map<List<SelectListItem>>(servicoApp.ObterServicosPorArea(
                    viewModel.AreaDestinoID.Value, viewModel.EhDestinoExterno, viewModel.AreaOrigemID ?? 0,
                    UsuarioLogado.UsuarioID));

            return View("~/Views/Tarefa/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult Upload()
        {
            var arquivo = Request.Files[0];
            var anxs = Anexos;
            if (arquivo != null && arquivo.ContentLength > 0)
            {
                using (var inputStream = arquivo.InputStream)
                {
                    var memoryStream = inputStream as MemoryStream;
                    if (memoryStream == null)
                    {
                        memoryStream = new MemoryStream();
                        inputStream.CopyTo(memoryStream);
                    }
                    var nomes = arquivo.FileName.Split('\\');
                    anxs.Add(new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() });
                }
            }

            Anexos = anxs;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult RemoverAnexo(string nome, bool tudo)
        {
            var anxs = Anexos;
            if (tudo)
                anxs.Clear();
            else
            {
                var anexo = anxs.FirstOrDefault(x => x.NomeArquivo == nome);
                if (anexo != null) anxs.Remove(anexo);
            }

            Anexos = anxs;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterServicos(int areaID, bool eHservicoExterno, int areaOrigemID)
        {
            return Json(servicoApp.ObterServicosPorArea(areaID, eHservicoExterno, areaOrigemID, UsuarioLogado.UsuarioID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterAreasDestino(int areaID)
        {
            return Json(areaApp.ObterDestinosTarefaPorAreaID(areaID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirTarefa", new { id })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirTarefa(int id)
        {
            return new EmitirRelatorio(tarefaApp.EmitirRelatorioTarefa(id));
        }

        private List<NovoAnexoViewModel> Anexos
        {
            get
            {
                var anx = TempData["AnexoTarefa"];
                return (List<NovoAnexoViewModel>)(anx != null ? TempData["AnexoTarefa"] : new List<NovoAnexoViewModel>());
            }
            set { TempData["AnexoTarefa"] = value; }
        }
        private ActionResult Consulta(PesquisaTarefaViewModel viewModel)
        {
            consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Tarefa/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }
    }
}