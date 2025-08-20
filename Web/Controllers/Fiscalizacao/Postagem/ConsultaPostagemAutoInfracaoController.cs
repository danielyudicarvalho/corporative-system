namespace MVC.Controllers.Fiscalizacao.Postagem
{
    using Application.Interfaces.Modules.Cadastro.Correios;
    using Application.Interfaces.Modules.Fiscalizacao.AutoInfracao;
    using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
    using Application.Interfaces.Modules.Postagem;
    using Application.ViewModel.Fiscalizacao.Postagem;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Business.Logic.Fiscalizacao.Postagem;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Postagem;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ControlePostagemAutoInfracaoController : BaseController
    {
        private const string _controller = "ControlePostagemAutoInfracao";
        private readonly ControlePostagemAutoInfracaoBusiness _business;
        private readonly IMotivoDevolucaoArApplication _motivoDevolucaoArApp;
        private readonly IAutoInfracaoApplication _autoInfracaoApp;
        private readonly IControlePostagemApplication _controlePostagemApp;
        private readonly IMotivoFiscalizacaoApplication _motivoFiscalizacaoApp;

        public ControlePostagemAutoInfracaoController(IMotivoDevolucaoArApplication motivoDevolucaoArApp, IAutoInfracaoApplication autoInfracaoApp, IControlePostagemApplication controlePostagemApp,
            IMotivoFiscalizacaoApplication motivoFiscalizacaoApp)
        {
            _motivoDevolucaoArApp = motivoDevolucaoArApp;
            _autoInfracaoApp = autoInfracaoApp;
            _controlePostagemApp = controlePostagemApp;
            _motivoFiscalizacaoApp = motivoFiscalizacaoApp;
            _business = new ControlePostagemAutoInfracaoBusiness();
        }

        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Fiscalizacao/Postagem/Index.cshtml", new ConsultaPostagemAutoInfracaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller),
                Fiscais = new PessoaFisicaBusiness().ObterFiscaisQuePreencheramFichaDeVisita(),
                Motivos = _motivoDevolucaoArApp.ObterMotivosUtilizadosEmAutoInfracaoSelectListItem(),
                LocaisObraServicoMotivoFiscalizacao = _motivoFiscalizacaoApp.ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização).ToList()

            });
        }

        [HttpPost, PermissaoAcesso("Index", _controller)]
        public ActionResult Filtrar(ConsultaPostagemAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Consulta = Mapper.Map<ConsultaPostagemAutoInfracao>(viewModel);
            return PartialView("~/Views/Fiscalizacao/Postagem/_Filtrar.cshtml", Pesquisar(viewModel));
        }

        private ConsultaPostagemAutoInfracaoViewModel Pesquisar(ConsultaPostagemAutoInfracaoViewModel viewModel)
        {
            _business.PaginaAtual = viewModel.PaginaAtual;
            _business.ConsultarPaginacao();
            viewModel.QtdItens = _business.QtdtItens;
            viewModel.QtdPaginas = _business.QtdPaginas;
            viewModel.Autos = _business.Autos?.ToList();
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
    }
}