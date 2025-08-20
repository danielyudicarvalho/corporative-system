using Domain.Logic.Entities.Cadastro.PJ;

namespace MVC.Controllers.Cadastro.Pessoa.Juridica
{
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.Cadastro.Pessoa.EntidadeClasse;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using System.Web.Mvc;

    public class EntidadeClassePJController : BaseController
    {
        private const string controller = "EntidadeClassePJ";
        private readonly EntidadeClassePJBusiness business;

        public EntidadeClassePJController()
        {
            business = new EntidadeClassePJBusiness();
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Cadastro/Pessoa/EntidadeClasse/Index.cshtml", new PesquisaPessoaJuridicaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index(PesquisaPessoaJuridicaViewModel viewModel, int paginaAtual = 1)
        {
            viewModel.PaginaAtual = paginaAtual;
            Consulta(viewModel);
            return PartialView("~/Views/Cadastro/Pessoa/EntidadeClasse/_ResultadoPesquisa.cshtml", viewModel);
        }

        private void Consulta(PesquisaPessoaJuridicaViewModel vm)
        {
            business.PaginaAtual = vm.PaginaAtual;
            business.Entidade = Mapper.Map<PesquisaPessoaJuridicaViewModel, PessoaJuridica>(vm);
            business.ConsultarPaginacao();
            vm.QtdItens = business.QtdtItens;
            vm.QtdPaginas = business.QtdPaginas;
            vm.Pessoas = business.Pessoas;
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Associar", controller)]
        public ActionResult Associar(int id)
        {
            var viewModel = new AssociarModalidadeEntidadeClasse { EntidadeClasse = business.Obter(id) };
            return View("~/Views/Cadastro/Pessoa/EntidadeClasse/Associar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Associar", controller)]
        public ActionResult Associar(AssociarModalidadeEntidadeClasse viewModel)
        {
            var entidadeBusiness = new EntidadeClasseModalidadeBusiness { UsuarioLogado = UsuarioLogado };
            entidadeBusiness.Associar(viewModel.EntidadeClasse?.PessoaID ?? 0, viewModel.Selecionadas);

            EmiteMensagem(entidadeBusiness.ObterMensagens());
            if (entidadeBusiness.EhValido)
                return RedirectToAction("Index");

            viewModel.EntidadeClasse = business.Obter(viewModel.EntidadeClasse?.PessoaID ?? 0);

            return View("~/Views/Cadastro/Pessoa/EntidadeClasse/Associar.cshtml", viewModel);
        }
    }
}