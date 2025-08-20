namespace MVC.Controllers.Fiscalizacao.Denuncia
{
    using Application.ViewModel.Relatorios;
    using Application.ViewModel.Fiscalizacao.Denuncia;
    using AutoMapper;
    using Architecture;
    using System.Web.Mvc;
    using Business.Logic.Fiscalizacao.Denuncia;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using Domain.Logic.Entities.Relatorios.Fiscalizacao;
    using System.Linq;
    public partial class DenunciaFiscalizacaoController
    {
        private readonly ConsultaDenunciaFiscalizacaoBusiness consultaBusiness = new ConsultaDenunciaFiscalizacaoBusiness();

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaDenunciaFiscalizacaoViewModel
            {
                EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea,
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Municipios = municipioApp.ObterMunicipiosDoMatoGrossoDoSul().ToList() 
            };
            
            if (UsuarioLogado.EhFuncionarioDoCrea)
            {
                viewModel.Fiscais = pessoaFisicaApp.ObterFiscaisQuePreencheramFichaDeVisitaSelectList();
                if (viewModel.Fiscais.Any(x => x.Value == UsuarioLogado.PessoaID.ToString()))
                    viewModel.FiscalPessoaID = UsuarioLogado.PessoaID;
            }

            return View("~/Views/Fiscalizacao/Denuncia/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult Filtrar(ConsultaDenunciaFiscalizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            consultaBusiness.UsuarioLogado = UsuarioLogado;
            consultaBusiness.Entidade = Mapper.Map<ConsultaDenunciaFiscalizacao>(viewModel);
            Pesquisar(ref viewModel);

            return PartialView("~/Views/Fiscalizacao/Denuncia/_Filtrar.cshtml", viewModel);
        }

        private void Pesquisar(ref ConsultaDenunciaFiscalizacaoViewModel viewModel)
        {
            consultaBusiness.PaginaAtual = viewModel.PaginaAtual;
            consultaBusiness.ConsultarPaginacao();
            viewModel.QtdItens = consultaBusiness.QtdtItens;
            viewModel.QtdPaginas = consultaBusiness.QtdPaginas;
            viewModel.Denuncias = consultaBusiness.Denuncias;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir",new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao,Url.Action("ImprimirPdf", new {id})));
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult ImprimirPdf(int id)
        {
            consultaBusiness.UsuarioLogado = UsuarioLogado;
            consultaBusiness.EntidadeRelatorio = new DenunciaRelatorio { ID = id };

            if (consultaBusiness.ExisteRelatorio())
               return new EmitirRelatorio(consultaBusiness.EmitirRelatorio());

            return RedirectToAction("AcessoNegado", "Autenticacao");
        }
    }
}