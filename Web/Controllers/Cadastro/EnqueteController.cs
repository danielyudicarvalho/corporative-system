namespace MVC.Controllers.Cadastro
{
    using System.Collections.Generic;
    using System.Linq;
    using Application.ViewModel.Cadastro.Enquete;
    using Business.Logic.Cadastro;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Architecture;
    using global::AutoMapper;
    using System.Web.Mvc;

    public class EnqueteController : BaseController
    {
        private const string controller = "Enquete";
        private readonly EnqueteBusiness business;

        public EnqueteController()
        {
            business = new EnqueteBusiness();
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaEnqueteViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) };

            return View("~/Views/Cadastro/Enquete/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpPost]
        public ActionResult Filtrar(PesquisaEnqueteViewModel viewModel)
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Enquete>(viewModel);
            Pesquisar(ref viewModel);

            return View("~/Views/Cadastro/Enquete/_Filtrar.cshtml", viewModel);
        }

        private void Pesquisar(ref PesquisaEnqueteViewModel viewModel)
        {
            business.PaginaAtual = viewModel.PaginaAtual;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Enquetes = business.Enquetes;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Enquete/Inserir.cshtml", new EnqueteViewModel());
        }


        [PermissaoAcesso("Inserir", controller)]
        [HttpPost]
        public ActionResult Inserir(EnqueteViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Enquete>(viewModel);
            business.Inserir();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");

            viewModel.Perguntas = new List<Domain.Logic.Entities.Cadastro.Pergunta>
            {
                new PerguntaBusiness().Obter(viewModel.PerguntaID ?? 0)
            };


            return View("~/Views/Cadastro/Enquete/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            var p = business.Obter(id);
            var viewModel = Mapper.Map<EnqueteViewModel>(p);

            return View("~/Views/Cadastro/Enquete/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        [HttpPost]
        public ActionResult Editar(EnqueteViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Enquete>(viewModel);
            business.Editar();

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Index");

            viewModel.Perguntas = new List<Domain.Logic.Entities.Cadastro.Pergunta>
            {
                new PerguntaBusiness().Obter(viewModel.PerguntaID ?? 0)
            };


            return View("~/Views/Cadastro/Enquete/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var enquete = business.Obter(id);
            var viewModel = Mapper.Map<VisualizarEnqueteViewModel>(enquete);
            viewModel.Enquete = enquete;

            return View("~/Views/Cadastro/Enquete/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(PesquisaEnqueteViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Ativar(id);
            EmiteMensagem(business.ObterMensagens(), true);
            business.Entidade = Mapper.Map<Enquete>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Cadastro/Enquete/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(PesquisaEnqueteViewModel viewModel, int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens(),true);
            business.Entidade = Mapper.Map<Enquete>(viewModel);
            Pesquisar(ref viewModel);
            return View("~/Views/Cadastro/Enquete/_Filtrar.cshtml", viewModel);
        }

        
        [HttpGet]
        public ActionResult Responder()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            var enquete = business.ObterEnqueteParaUsuarioLogado();
            if (enquete == null) return RedirectToAction("Index", "Home");

            var viewModel = new RespostaEnqueteViewModel
            {
                Enquete = enquete,
                Respostas =
                    enquete.Pergunta.Respostas.Select(u => new ItemRespostaEnqueteViewModel {RespostaID = u.RespostaID})
                        .ToList()
            };

            viewModel.EhMultiplaEscolha = enquete.Pergunta.EhMultiplaEscolha;

            return View("~/Views/Cadastro/Enquete/Responder.cshtml", viewModel);
        }


        [HttpPost]
        public ActionResult Responder(RespostaEnqueteViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            foreach (var rep in viewModel.Respostas.Where(x=>x.Selecionado == viewModel.EhMultiplaEscolha))
                business.EnqueteRespostas.Add(new EnqueteResposta {RespostaID = rep.RespostaID , RespostaDiscursiva =  rep.RespostaDiscursiva});

            business.UsuarioLogado = UsuarioLogado;
            business.Responder(viewModel.Enquete.EnqueteID);

            var msgs = business.ObterMensagens();
            EmiteMensagem(msgs);

            if (msgs.Any(x => x.Tipo == ETipoMensagem.ERRO_DE_VALIDAÇÃO))
            {
                viewModel.Enquete = business.Entidade;
                return View("~/Views/Cadastro/Enquete/Responder.cshtml", viewModel);
            }

            var enquete = business.ObterEnqueteParaUsuarioLogado();

            return enquete == null ? RedirectToAction("Index", "Home") : RedirectToAction("Responder");
        }

    }
}