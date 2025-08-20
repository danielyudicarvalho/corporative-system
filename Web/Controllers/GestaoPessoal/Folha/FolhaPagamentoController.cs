using System.Web.Mvc;
using Application.Interfaces.Modules.GestaoPessoal.Folha;
using Application.ViewModel.GestaoPessoal.Folha;
using Domain.Logic.ConstantTypes;
using MVC.Architecture;

namespace MVC.Controllers.GestaoPessoal.Folha
{
    public class FolhaPagamentoController : BaseController
    {
        private const string controller = "FolhaPagamento";
        private readonly IConsultaFolhaPagamentoApplication consultaFolhaApp;
        private readonly IFolhaPagamentoApplication folhaPagamentoApp;

        public FolhaPagamentoController(IConsultaFolhaPagamentoApplication consultaFolhaApp, IFolhaPagamentoApplication folhaPagamentoApp)
        {
            this.consultaFolhaApp = consultaFolhaApp;
            this.folhaPagamentoApp = folhaPagamentoApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/GestaoPessoal/Folha/Index.cshtml", new ConsultaFolhaPagamentoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaFolhaPagamentoPaginacao(ConsultaFolhaPagamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);

            return PartialView("~/Views/GestaoPessoal/Folha/_ResultadoPaginacao.cshtml", viewModel);
        }


        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/GestaoPessoal/Folha/Inserir.cshtml", new FolhaPagamentoViewModel());
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(FolhaPagamentoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {

                folhaPagamentoApp.Inserir(viewModel, UsuarioLogado);
                EmiteMensagem(folhaPagamentoApp.Entidade.ObterMensagens());
                if (folhaPagamentoApp.Entidade.EhValido)
                    return RedirectToAction("Index");
            }

            return View("~/Views/GestaoPessoal/Folha/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = consultaFolhaApp.ObterPorID(id);

            if (viewModel == null || viewModel.FolhaPagamentoID == 0) return RedirectToAction("Index");

            return View("~/Views/GestaoPessoal/Folha/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(FolhaPagamentoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                folhaPagamentoApp.Editar(viewModel, UsuarioLogado);
                EmiteMensagem(folhaPagamentoApp.Entidade.ObterMensagens());
                if (folhaPagamentoApp.Entidade.EhValido)
                    return RedirectToAction("Index");

            }

            return View("~/Views/GestaoPessoal/Folha/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaFolhaPagamentoViewModel viewModel)
        {
            folhaPagamentoApp.AlterarSituacao(id, ESituacaoFolhaPagamento.CANCELADO, UsuarioLogado);
            EmiteMensagem(folhaPagamentoApp.Entidade.ObterMensagens());

            Consulta(ref viewModel);

            return PartialView("~/Views/GestaoPessoal/Folha/_ResultadoPaginacao.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(int id, ConsultaFolhaPagamentoViewModel viewModel)
        {
            folhaPagamentoApp.AlterarSituacao(id, ESituacaoFolhaPagamento.ATIVO, UsuarioLogado);
            EmiteMensagem(folhaPagamentoApp.Entidade.ObterMensagens());

            Consulta(ref viewModel);

            return PartialView("~/Views/GestaoPessoal/Folha/_ResultadoPaginacao.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = consultaFolhaApp.ObterPorID(id);

            if (viewModel == null || viewModel.FolhaPagamentoID == 0) return RedirectToAction("Index");

            return View("~/Views/GestaoPessoal/Folha/Visualizar.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaFolhaPagamentoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaFolhaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

    }
}