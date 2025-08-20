namespace MVC.Controllers.Cadastro.Avaliacao
{
    using Application.ViewModel.Relatorios;
    using Application.ViewModel.Cadastro.Avaliacao;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro.Avaliacao;
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using Domain.Logic.Entities.Relatorios.Cadastro;
    using System.Linq;
    using System.Web.Mvc;

    public class AvaliacaoPessoaController : BaseController
    {
        private const string controller = "AvaliacaoPessoa";
        private readonly AvaliacaoPessoaBusiness _business;
        private readonly AvaliacaoBusiness _avaliacaoBusiness;

        public AvaliacaoPessoaController()
        {
            _business = new AvaliacaoPessoaBusiness();
            _avaliacaoBusiness = new AvaliacaoBusiness();
        }
        
        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(int id, int avaliacaoPessoaID)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirAvaliacao", new { id, avaliacaoPessoaID = avaliacaoPessoaID })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirAvaliacao(int id, int avaliacaoPessoaID)
        {
            _avaliacaoBusiness.UsuarioLogado = UsuarioLogado;
            _avaliacaoBusiness.EntidadeRelatorio = new AvaliacaoRelatorio { AvaliacaoID = id, AvaliacaoPessoaID = avaliacaoPessoaID };
            _avaliacaoBusiness.ExisteRelatorio();

            if (!_avaliacaoBusiness.EhValido)
                return AlertErro(_avaliacaoBusiness.ObterMensagens());

            return new EmitirRelatorio(_avaliacaoBusiness.EmitirRelatorio());
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if(!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if(!UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("Index", "Home");

            //TODO: Descomentar quando for para produção.
            //if(!WebConfig.TipoPublicacao.ToLower().Equals("PRODUCAO")) return RedirectToAction("Index", "Home");

            var viewModel = new ConsultaAvaliacaoPessoaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller), PaginaAtual = 1};
            Pesquisar(ref viewModel);

            return View("~/Views/Cadastro/Avaliacao/Pessoa/Index.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("Index", controller)]
        public ActionResult Filtrar(ConsultaAvaliacaoPessoaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Pesquisar(ref viewModel);

            return PartialView("~/Views/Cadastro/Avaliacao/Pessoa/_Filtrar.cshtml", viewModel);
        }

        private void Pesquisar(ref ConsultaAvaliacaoPessoaViewModel viewModel)
        {
            _business.PaginaAtual = viewModel.PaginaAtual;
            _business.UsuarioLogado = UsuarioLogado;
            _business.ConsultarPaginacao();
            viewModel.QtdItens = _business.QtdtItens;
            viewModel.QtdPaginas = _business.QtdPaginas;
            viewModel.AvaliacoesPessoas = _business.AvaliacoesPessoas;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Avaliar", controller)]
        public ActionResult Avaliar(int id)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            if (!_business.PodeAvaliarPessoa(id))
            {
                EmiteMensagem(_business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var avaliacaoRespostas = _business.CarregarPerguntas(_business.Entidade,
                                                                _business.Entidade.RespostasPares.ToList(),
                                                                true);
            var viewModel = new AvaliarViewModel
            {
                AvaliacaoPessoa = _business.Entidade,
                AvaliacaoPessoaID = _business.Entidade.AvaliacaoPessoaID,
                AvaliacaoRespostas = avaliacaoRespostas
            };

            return View("~/Views/Cadastro/Avaliacao/Pessoa/Avaliar.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Avaliar", controller)]        
        public ActionResult Avaliar(AvaliarViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            var avaliacao = Mapper.Map<AvaliacaoPessoa>(viewModel);
            _business.AvaliarPessoa(avaliacao);
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido)            
                return RedirectToAction("Index");
            
            viewModel.AvaliacaoPessoa = _business.Entidade;
            viewModel.AvaliacaoPessoaID = _business.Entidade.AvaliacaoPessoaID;
            viewModel.AvaliacaoRespostas = _business.CarregarPerguntas(_business.Entidade, viewModel.AvaliacaoRespostas, true);

            return View("~/Views/Cadastro/Avaliacao/Pessoa/Avaliar.cshtml", viewModel);
        }
    }
}