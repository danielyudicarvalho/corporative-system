namespace MVC.Controllers.Cadastro.RenovacaoTerco
{
    using Application.ViewModel.Cadastro.RenovacaoTerco.Calendario;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class CalendarioRenovacaoTercoController
    {
        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/RenovacaoTerco/Calendario/Manutencao/Index.cshtml", new PesquisaCalendarioRenovacaoTercoViewModel
            {
                Exercicios = _business.ObterExerciciosParaManutencao().Select(e => new SelectListItem { Text = e.ToString(), Value = e.ToString() }).ToList(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller)
            });
        }

        [PermissaoAcesso("Index", _controller), HttpGet]
        public ActionResult ConsultaCalendarioRenovacaoTercoPaginacao(PesquisaCalendarioRenovacaoTercoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<CalendarioRenovacaoTerco>(viewModel);
            return PartialView("~/Views/Cadastro/RenovacaoTerco/Calendario/Manutencao/_ResultadoPaginacao.cshtml", Pesquisar(viewModel));
        }

        private PesquisaCalendarioRenovacaoTercoViewModel Pesquisar(PesquisaCalendarioRenovacaoTercoViewModel viewModel)
        {
            _business.PaginaAtual = viewModel.PaginaAtual;
            _business.ConsultarPaginacao();
            viewModel.QtdItens = _business.QtdtItens;
            viewModel.QtdPaginas = _business.QtdPaginas;
            viewModel.Calendarios = _business.Calendarios?.ToList() ?? new List<CalendarioRenovacaoTerco>();
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
    }
}