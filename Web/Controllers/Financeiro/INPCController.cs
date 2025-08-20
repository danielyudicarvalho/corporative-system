using AutoMapper;
using Business.Logic.Financeiro;
using Domain.Logic.Entities.Financeiro;
using MVC.Architecture;
using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.Financeiro.INPC;

namespace MVC.Controllers.Financeiro
{
    public class INPCController : BaseController
    {
        private const string controller = "INPC";
        private readonly INPCBusiness business;

        public INPCController()
        {
            business = new INPCBusiness();
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            var viewModel = new ConsultaINPCViewModel();
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.Anos = business.ObterAnosCadastrados().Select(x => new SelectListItem { Text = x.ToString(), Value = x.ToString() }).ToList();
            return View("~/Views/Financeiro/INPC/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult Index(ConsultaINPCViewModel viewModel, int paginaAtual = 1)
        {
            business.PaginaAtual = paginaAtual;
            business.Entidade = Mapper.Map<ConsultaINPCViewModel, INPC>(viewModel);
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.INPCs = business.INPCs;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.Anos = business.ObterAnosCadastrados().Select(x => new SelectListItem { Text = x.ToString(), Value = x.ToString() }).ToList();
            return PartialView("~/Views/Financeiro/INPC/_ResultadoPesquisa.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Financeiro/INPC/Inserir.cshtml", new INPCViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(INPCViewModel vm)
        {
            business.Entidade = Mapper.Map<INPC>(vm);
            business.UsuarioLogado = UsuarioLogado;            
            business.Salvar();
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");
            
            return View("~/Views/Financeiro/INPC/Inserir.cshtml", vm);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            var i = business.Obter(id);
            var viewModel = new INPCViewModel()
            {
                AnoReferencia = i.AnoReferencia,
                MesReferencia = i.MesReferencia,
                Porcentagem = i.Porcentagem,
                INPCID = i.INPCID
            };
            return View("~/Views/Financeiro/INPC/Inserir.cshtml", viewModel);
        }
        
        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaINPCViewModel viewModel, int paginaAtual = 1)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens());
            return Index(viewModel, paginaAtual);
            //return PartialView("~/Views/Financeiro/INPC/_ResultadoPesquisa.cshtml", business.Entidade);
        }
    }
}