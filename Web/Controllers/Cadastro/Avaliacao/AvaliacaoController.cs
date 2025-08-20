using Application.Interfaces.Modules.Cadastro.PessoaFisica;

namespace MVC.Controllers.Cadastro.Avaliacao
{
    using Application.Interfaces.Modules.Cadastro.Avaliacao;
    using Application.ViewModel.Cadastro.Avaliacao;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Autenticacao;
    using Business.Logic.Cadastro;
    using Business.Logic.Cadastro.Avaliacao;
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using System.Linq;
    using System.Web.Mvc;
    public partial class AvaliacaoController : BaseController
    {
        private const string controller = "Avaliacao";
        private readonly AvaliacaoBusiness business;
        private readonly AvaliacaoPessoaBusiness avaliacaoPessoaBusiness;
        private readonly UsuarioBusiness usuarioBusiness;
        private readonly PessoaFisicaBusiness pessoaFisicaBusiness;
        private readonly AreaBusiness areaBusiness;
        private readonly IConsultaAvaliacaoApplication consultaAvaliacaoApp;
        private readonly IPessoaFisicaApplication pessoaFisicaApp;

        public AvaliacaoController(IConsultaAvaliacaoApplication consultaAvaliacaoApp, IPessoaFisicaApplication pessoaFisicaApp)
        {
            this.consultaAvaliacaoApp = consultaAvaliacaoApp;
            this.pessoaFisicaApp = pessoaFisicaApp;
            business = new AvaliacaoBusiness();
            avaliacaoPessoaBusiness = new AvaliacaoPessoaBusiness();
            usuarioBusiness = new UsuarioBusiness();
            pessoaFisicaBusiness = new PessoaFisicaBusiness();
            areaBusiness = new AreaBusiness();
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Avaliacao/Inserir/Inserir.cshtml", new AvaliacaoViewModel());
        }

        [PermissaoAcesso("Inserir", controller),HttpPost]
        public ActionResult Inserir(AvaliacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Avaliacao>(viewModel);
            business.Inserir();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Pergunta", new { id = business.Entidade.AvaliacaoID });

            return View("~/Views/Cadastro/Avaliacao/Inserir/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.ObterParaEdicao(id);
            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<AvaliacaoViewModel>(business.Entidade);

            return View("~/Views/Cadastro/Avaliacao/Inserir/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller),HttpPost]
        public ActionResult Editar(AvaliacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Avaliacao>(viewModel);
            business.Editar();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Pergunta", new { id = viewModel.AvaliacaoID });

            return View("~/Views/Cadastro/Avaliacao/Inserir/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Pergunta(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new AvaliacaoPerguntaViewModel { Avaliacao = business.Obter(id) };
            viewModel.Perguntas = viewModel.Avaliacao.AvaliacaoPerguntas.AsQueryable();

            return View("~/Views/Cadastro/Avaliacao/Inserir/Pergunta.cshtml", viewModel);
        }

        public ActionResult Finalizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Ativar(id);
            EmiteMensagem(business.ObterMensagens());

            return !business.EhValido ? RedirectToAction("Pergunta", new { id }) : RedirectToAction("Index");
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.ObterAvaliacao(id);
            if (business.Entidade == null)
                return RedirectToAction("Index");

            return View("~/Views/Cadastro/Avaliacao/Consulta/Visualizar.cshtml", business.Entidade);
        }

        [PermissaoAcesso("Inserir", controller),HttpPost]
        public ActionResult AssociarPergunta(AvaliacaoPerguntaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.AssociarPergunta(viewModel.Avaliacao.AvaliacaoID, viewModel.PerguntasSelecionadas, viewModel.TipoCompetenciaValorID.Value);
            viewModel.Perguntas = business.Entidade.AvaliacaoPerguntas.AsQueryable();

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());

            return PartialView("~/Views/Cadastro/Avaliacao/Inserir/_Pergunta.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverPergunta(int avaliacaoID, int perguntaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.RemoverPergunta(avaliacaoID, perguntaID);
            var viewModel = new AvaliacaoPerguntaViewModel
            {
                Perguntas = business.Entidade?.AvaliacaoPerguntas.AsQueryable()
            };
            EmiteMensagem(business.ObterMensagens());

            return PartialView("~/Views/Cadastro/Avaliacao/Inserir/_Pergunta.cshtml", viewModel);
        }
    }
}