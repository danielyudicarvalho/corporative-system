using System.Linq;

namespace MVC.Controllers.Receituario
{
    using Application.ViewModel.Receituario.Manutencao;
    using Architecture;
    using System.Web.Mvc;
    public partial class ReceitaAgronomicaController
    {
        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Receituario/Manutencao/Index.cshtml", new PesquisaReceitaAgronomicaViewModel
            {
                UsuarioLogado = UsuarioLogado,
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Credenciadas = receitaAgroCredenciamentoApp.ObterTodosCredenciamentosQueEmitiramReceitasSelectList(UsuarioLogado),
                MunicipiosMS =  municipioApp.ObterMunicipiosDoMatoGrossoDoSul().ToList()
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult PesquisaReceita(PesquisaReceitaAgronomicaViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Receituario/Manutencao/_ResultadoPesquisa.cshtml", Pesquisar(vm));
        }

        private PesquisaReceitaAgronomicaViewModel Pesquisar(PesquisaReceitaAgronomicaViewModel viewModel)
        {
            consultaReceitaAgronomicaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
            return viewModel;
        }
    }
}