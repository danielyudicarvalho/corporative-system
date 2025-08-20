using System.Web.Mvc;
using Application.ViewModel.Administracao;
using AutoMapper;
using Business.Logic.Administracao;
using Domain.Logic.Entities.Administracao;
using MVC.Architecture;

namespace MVC.Controllers.Administracao
{
    public class AuditoriaController : BaseController
    {

        private readonly AuditoriaBusiness business;
        private const string controller = "Auditoria";

        public AuditoriaController()
        {
            business = new AuditoriaBusiness();
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            var viewModel = new AuditoriaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Tabelas = business.ObterTabelas()
            };

            return View("~/Views/Administracao/Auditoria/Index.cshtml",viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult PesquisarAuditoria(AuditoriaViewModel viewModel)
        {
            business.Entidade = Mapper.Map<Auditoria>(viewModel);
            business.PaginaAtual = viewModel.PaginaAtual;
            business.UsuarioLogado = UsuarioLogado;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Auditorias = business.Auditorias;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Administracao/Auditoria/_ResultadoPesquisaAuditoriaMnt.cshtml", viewModel);
        }
        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Visualizar(long id)
        {
            var viewModel = new AuditoriaViewModel { Auditoria = business.Obter(id) };
            return View("~/Views/Administracao/Auditoria/Visualizar.cshtml", viewModel);
        }
    }
}