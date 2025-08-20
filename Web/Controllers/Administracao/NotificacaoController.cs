namespace MVC.Controllers.Administracao
{
    using Architecture;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.ViewModel.Administracao.Notificacao;
    using AutoMapper;
    using Business.Logic.Administracao.Notificacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao.Notificacao;
    using Application.Interfaces.Modules.Autenticacao.Perfil;

    public partial class NotificacaoController : BaseController
    {
        private const string controller = "Notificacao";

        private readonly NotificacaoBusiness business;        
        private readonly IConsultaCaixaEntradaNotificacaoApplication caixaEntradaApp;
        private readonly IConsultaNotificacaoApplication consultaNotificacaoApp;
        private readonly IPerfilApplication perfilApp;

        public NotificacaoController(IConsultaCaixaEntradaNotificacaoApplication caixaEntradaApp, IConsultaNotificacaoApplication consultaNotificacaoApp, IPerfilApplication perfilApp)
        {
            this.caixaEntradaApp = caixaEntradaApp;
            this.consultaNotificacaoApp = consultaNotificacaoApp;
            business = new NotificacaoBusiness();            
            this.perfilApp = perfilApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Administracao/Notificacao/Index.cshtml", new ConsultaNotificacaoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaNotificacaoPaginacao(ConsultaNotificacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = consultaNotificacaoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Administracao/Notificacao/_ResultadoNotificacaoPaginacao.cshtml", viewModel);
        }


        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            var viewModel = new NotificacaoViewModel { Perfis = perfilApp.ObterTodosAtivos() };

            return View("~/Views/Administracao/Notificacao/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        [ValidateInput(false)]
        public ActionResult Inserir(NotificacaoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                business.Entidade = Mapper.Map<NotificacaoViewModel, Notificacao>(viewModel);
                business.UsuarioLogado = UsuarioLogado;
                ConfigurarInserir(viewModel);
                business.Inserir();
                EmiteMensagem(business.ObterMensagens());
                if (business.EhValido)
                    return RedirectToAction("Index");

            }
            viewModel.Perfis = perfilApp.ObterTodosAtivos();

            return View("~/Views/Administracao/Notificacao/Inserir.cshtml", viewModel);
        }


        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Obter(id);
            var viewModel = Mapper.Map<VisualizarNotificacaoDetalhadaViewModel>(business.Entidade);

            return View("~/Views/Administracao/Notificacao/Visualizar.cshtml", viewModel);
        }

        public JsonResult Atualizar(int id)
        {
            var retorno = AtualizarNotificacaoLida(id);

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        private void ConfigurarInserir(NotificacaoViewModel viewModel)
        {

            if (viewModel.PerfisSelecionado != null)
                foreach (var item in viewModel.PerfisSelecionado)
                    business.Entidade.Perfis.Add(new Perfil { PerfilID = item });

            if (viewModel.UsuariosPermitidos != null)
                foreach (var id in viewModel.UsuariosPermitidos)
                    business.Entidade.Usuarios.Add(new Usuario { UsuarioID = id });

        }

        private bool AtualizarNotificacaoLida(int id)
        {
            var notificacaoLidaBusiness = new NotificacaoLidaBusiness { UsuarioLogado = UsuarioLogado };
            notificacaoLidaBusiness.AtualizarNotificacaoLida(id);
            return notificacaoLidaBusiness.EhValido;
        }

        private ETipoPublicacao retornaETipoPublicacaoAplicacao()
        {
            if (Configuracao.TipoPublicacao.Equals("Producao"))
                return ETipoPublicacao.PRODUÇÃO;

            switch (Configuracao.TipoPublicacao)
            {
                case "Homologacao":
                    return ETipoPublicacao.HOMOLOGAÇÃO;
                case "Teste":
                    return ETipoPublicacao.TESTE;
                case "Treinamento":
                    return ETipoPublicacao.TREINAMENTO;
                case "DESENVOLVIMENTO":
                    return ETipoPublicacao.DESENVOLVIMENTO;
                default:
                    return ETipoPublicacao.HOMOLOGAÇÃO;
            }
        }
    }
}