using System.Web.Mvc;
using Application.ViewModel.Administracao;
using AutoMapper;
using Business.Logic.Administracao;
using Domain.Logic.Entities.Administracao;
using MVC.Architecture;

namespace MVC.Controllers.Administracao
{
    public class LogSistemaController : BaseController
    {
        private readonly LogSistemaBusiness business;
        private const string controller = "LogSistema";

        public LogSistemaController()
        {
            business = new LogSistemaBusiness();
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            var viewModel = new LogSistemaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            return View("~/Views/Administracao/LogSistema/Index.cshtml",viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult PesquisarLogs(LogSistemaViewModel viewModel)
        {
            business.Entidade = Mapper.Map<LogSistema>(viewModel);
            business.PaginaAtual = viewModel.PaginaAtual;
            business.UsuarioLogado = UsuarioLogado;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Logs = business.Logs;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Administracao/LogSistema/_ResultadoPesquisaLogSistemaMnt.cshtml", viewModel);
        }
        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(long id)
        {
            var viewModel = new LogSistemaViewModel { LogSistema = business.Obter(id) };
            return View("~/Views/Administracao/LogSistema/Visualizar.cshtml", viewModel);
        }
    }
}