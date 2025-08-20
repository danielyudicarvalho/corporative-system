namespace MVC.Controllers.Cadastro.Pergunta
{
    using Application.ViewModel.Cadastro.Pergunta;
    using Application.ViewModel.Cadastro.Pergunta.Resposta;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using System.Linq;
    using System.Web.Mvc;

    public class PerguntaController : BaseController
    {
        private const string _controller = "Pergunta";
        private readonly PerguntaBusiness _business;

        public PerguntaController()
        {
            _business = new PerguntaBusiness();
        }

        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaPerguntaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller) };

            return View("~/Views/Cadastro/Pergunta/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", _controller)]
        public ActionResult Filtrar(PesquisaPerguntaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<Pergunta>(viewModel);
            Pesquisar(ref viewModel);

            return View("~/Views/Cadastro/Pergunta/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Pergunta/Inserir.cshtml", new PerguntaViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir(PerguntaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<Pergunta>(viewModel);
            _business.Inserir();
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Resposta", new { id = _business.Entidade.PerguntaID });

            return View("~/Views/Cadastro/Pergunta/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", _controller)]
        public ActionResult Editar(int id)
        {
            var p = _business.Obter(id);
            var viewModel = Mapper.Map<PerguntaViewModel>(p);
            return View("~/Views/Cadastro/Pergunta/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", _controller)]
        public ActionResult Editar(PerguntaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            _business.UsuarioLogado = UsuarioLogado;
            _business.Entidade = Mapper.Map<Pergunta>(viewModel);
            _business.Editar();
            EmiteMensagem(_business.ObterMensagens());

            if (_business.EhValido) return RedirectToAction("Resposta", new { id = _business.Entidade.PerguntaID });

            return View("~/Views/Cadastro/Pergunta/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", _controller)]
        public ActionResult Resposta(int id)
        {
            var p = _business.Obter(id);
            var viewModel = Mapper.Map<PerguntaViewModel>(p);
            viewModel.RespostaViewModel.Respostas = p.Respostas.ToList();
            viewModel.RespostaViewModel.PerguntaID = p.PerguntaID;
            return View("~/Views/Cadastro/Pergunta/Resposta.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("NovaResposta", _controller)]
        public ActionResult NovaResposta(RespostaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var respostaBusiness = new RespostaBusiness
            {
                Entidade = Mapper.Map<Resposta>(viewModel),
                UsuarioLogado = UsuarioLogado
            };
            respostaBusiness.Inserir();

            if (!respostaBusiness.EhValido) return AlertErro(_business.ObterMensagens());

            viewModel.Respostas = respostaBusiness.ObterRespostasPorPergunta(respostaBusiness.Entidade.PerguntaID);
            EmiteMensagem(respostaBusiness.ObterMensagens(), true);
            return View("~/Views/Cadastro/Pergunta/Resposta/_Respostas.cshtml", viewModel);
        }

        [PermissaoAcesso("NovaResposta", _controller)]
        public ActionResult CancelarResposta(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var respostaBusiness = new RespostaBusiness { UsuarioLogado = UsuarioLogado };
            respostaBusiness.Cancelar(id);

            var viewModel = new RespostaViewModel { Respostas = respostaBusiness.ObterRespostasPorPergunta(respostaBusiness.Entidade.PerguntaID) };
            EmiteMensagem(respostaBusiness.ObterMensagens(), true);
            return View("~/Views/Cadastro/Pergunta/Resposta/_Respostas.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", _controller)]
        public ActionResult Cancelar(PesquisaPerguntaViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.Cancelar(id);
            EmiteMensagem(_business.ObterMensagens(), true);
            _business.Entidade = Mapper.Map<Pergunta>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Cadastro/Pergunta/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", _controller)]
        public ActionResult ObterPerguntaAtiva(string descricao)
        {
            var usu = _business.ObterPerguntaAtivaComResposta(descricao).ToList();
            var usuarios = usu.Select(x => new { id = x.PerguntaID, text = x.Descricao });
            return Json(usuarios, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", _controller)]
        public ActionResult ObterPerguntaAtivaComCodigo(string descricao)
        {
            var usu = _business.ObterPerguntaAtivaComResposta(descricao).ToList();
            var usuarios = usu.Select(x => new { id = x.PerguntaID, text = x.PerguntaID + " - " + x.Descricao });
            return Json(usuarios, JsonRequestBehavior.AllowGet);
        }

        private void Pesquisar(ref PesquisaPerguntaViewModel viewModel)
        {
            _business.PaginaAtual = viewModel.PaginaAtual;
            _business.ConsultarPaginacao();
            viewModel.QtdItens = _business.QtdtItens;
            viewModel.QtdPaginas = _business.QtdPaginas;
            viewModel.Perguntas = _business.Perguntas;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
        }
    }
}