namespace MVC.Controllers.Autenticacao
{
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.ViewModel.Autenticacao.Usuario;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Autenticacao;
    using Business.Logic.Cadastro;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;

    [Authorize]
    public partial class UsuarioController : BaseController
    {
        private const string controller = "Usuario";
        private readonly UsuarioBusiness _business;
        private readonly IUsuarioApplication _usuarioApp;

        public UsuarioController(IUsuarioApplication usuarioApp)
        {
            _business = new UsuarioBusiness();
            _usuarioApp = usuarioApp;
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Autenticacao/Usuario/Index.cshtml", new PesquisaUsuarioViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult PesquisarUsuarioMnt(PesquisaUsuarioViewModel viewModel)
        {
            Pesquisa(viewModel);
            return PartialView("~/Views/Autenticacao/Usuario/_ResultadoPesquisaUsuarioMnt.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Autenticacao/Usuario/Inserir.cshtml", new UsuarioViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(UsuarioViewModel viewModel)
        {
            _business.Entidade = Mapper.Map<Usuario>(viewModel);
            _business.Inserir(UsuarioLogado);
            if (_business.EhValido)
            {
                AdicionarMensagens(_business.ObterMensagens());

                if (!new EnviarEmail().EnviarEmailSenha(_business.Entidade, true)) AdicionarMensagem("Não foi possível enviar a nova senha!", ETipoMensagem.ERRO);

                EmiteMensagem();
                return RedirectToAction("Index");
            }

            EmiteMensagem(_business.ObterMensagens());
            return View("~/Views/Autenticacao/Usuario/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            var usuario = _business.Obter(id);
            var viewModel = Mapper.Map<UsuarioViewModel>(usuario.PessoaFisica);
            viewModel.GrupoAcessoPerfils = new GrupoAcessoPerfilBusiness().Obter(UsuarioLogado.GrupoAcessoPerfilID);
            viewModel.GrupoAcessoPerfisPermitidos = usuario.UsuarioGrupoAcessoPerfilsAtivos.Select(x => x.GrupoAcessoPerfilID).ToList();
            viewModel.Email = usuario.Email;
            return View("~/Views/Autenticacao/Usuario/Editar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(UsuarioViewModel viewModel)
        {
            _business.Entidade = Mapper.Map<Usuario>(viewModel);
            _business.UsuarioLogado = UsuarioLogado;
            _business.Editar(viewModel.GrupoAcessoPerfisPermitidos);
            EmiteMensagem(_business.ObterMensagens());
            if (_business.EhValido) return RedirectToAction("Index");

            var usuario = _business.ObterPorCpf(viewModel.Cpf);
            viewModel.GrupoAcessoPerfils = new GrupoAcessoPerfilBusiness().Obter(UsuarioLogado.GrupoAcessoPerfilID);
            viewModel.GrupoAcessoPerfisPermitidos = usuario.UsuarioGrupoAcessoPerfilsAtivos.Select(x => x.GrupoAcessoPerfilID).ToList();
            return View("~/Views/Autenticacao/Usuario/Editar.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ExistePessoaUsuario(string cpf)
        {
            var viewModel = new UsuarioViewModel();
            _business.ValidaUsuarioCadastro(cpf);
            viewModel.EhValido = _business.EhValido;

            if (_business.EhValido)
            {
                var pessoaBusiness = new PessoaFisicaBusiness();
                var pessoa = pessoaBusiness.Obter(cpf);
                if (pessoa != null) viewModel = Mapper.Map<UsuarioViewModel>(pessoa);
            }

            EmiteMensagem(_business.ObterMensagens());
            return PartialView("~/Views/Autenticacao/Usuario/_Usuario.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, PesquisaUsuarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("PesquisarUsuarioMnt", viewModel);

            _business.Cancelar(id, UsuarioLogado);
            EmiteMensagem(_business.ObterMensagens());
            return RedirectToAction("PesquisarUsuarioMnt", viewModel);
        }

        [Authorize]
        public ActionResult Visualizar()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _usuarioApp.ObterParaVisualizar(UsuarioLogado);
            if (viewModel.EhValido) return View("~/Views/Autenticacao/Usuario/Visualizar/Visualizar.cshtml", ConfigurarParaVisualizar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [Authorize]
        public ActionResult AlterarFoto(string VoltarActionOrigem, string VoltarControllerOrigem)
        {
            return View("~/Views/Autenticacao/Usuario/AlterarFoto.cshtml", new AlterarFotoViewModel { VoltarActionOrigem = VoltarActionOrigem, VoltarControllerOrigem = VoltarControllerOrigem });
        }

        [Authorize, HttpPost, ValidateInput(false)]
        public ActionResult Upload(AlterarFotoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) RedirectToAction("UsuarioNaoEstaLogado");

            var arquivo = Request.Files[0];

            if (arquivo == null || arquivo.ContentLength <= 0)
            {
                AdicionarMensagem("Selecione uma nova imagem!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem(true);
                return View("~/Views/Autenticacao/Usuario/AlterarFoto.cshtml", viewModel);
            }

            var image = new WebImage(arquivo.InputStream);
            image.Resize(110, 110 * image.Height / image.Width);
            var nomes = arquivo.FileName.Split('\\');
            viewModel.Anexo = new NovoAnexoViewModel { Arquivo = image.GetBytes(), NomeArquivo = nomes.Last() };
            _usuarioApp.SalvarAvatar(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return View("~/Views/Autenticacao/Usuario/AlterarFoto.cshtml", viewModel);

            UsuarioLogado.AvatarArquivoID = viewModel.Anexo.ArquivoID;

            if (!string.IsNullOrEmpty(viewModel.VoltarActionOrigem) && !string.IsNullOrEmpty(viewModel.VoltarControllerOrigem)) return RedirectToAction(viewModel.VoltarActionOrigem, viewModel.VoltarControllerOrigem);

            return RedirectToAction("Visualizar");
        }

        [Authorize]
        public ActionResult AutoCompleteUsuario(string nome)
        {
            return Json(_business.ObtemUsuariosPorNome(nome).ToList().Select(x => new { id = x.UsuarioID, text = x.PessoaFisica.Nome }), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, Authorize]
        public ActionResult RedefinirSenhaDeUsuarioPorFuncionarioDoDTI(string cpf, PesquisaUsuarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.RedefinirSenhaDeUsuarioPorFuncionarioDoDTI(WebConfig.TipoPublicacao.ToLower().StartsWith("produ"), cpf);
            EmiteMensagem(_business.ObterMensagens());
            Pesquisa(viewModel);
            return PartialView("~/Views/Autenticacao/Usuario/_ResultadoPesquisaUsuarioMnt.cshtml", viewModel);
        }

        [Authorize]
        public ActionResult ConfiguracaoNotificacao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _usuarioApp.ObterParaConfigurarNotificacao(UsuarioLogado);
            if (viewModel.EhValido) return View("~/Views/Autenticacao/Usuario/ConfiguracaoNotificacao.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index", "Home");
        }

        [Authorize, HttpPost]
        public ActionResult ConfiguracaoNotificacao(ConfiguracaoNotificacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _usuarioApp.InserirConfiguracaoNotificacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar");

            return View("~/Views/Autenticacao/Usuario/ConfiguracaoNotificacao.cshtml", viewModel);
        }

        private void Pesquisa(PesquisaUsuarioViewModel viewModel)
        {
            _business.Entidade = Mapper.Map<Usuario>(viewModel);
            _business.PaginaAtual = viewModel.PaginaAtual;
            _business.ConsultarPaginacao();
            viewModel.QtdItens = _business.QtdtItens;
            viewModel.QtdPaginas = _business.QtdPaginas;
            viewModel.Usuarios = _business.Usuarios;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogadoPodeResetarSenha = !WebConfig.TipoPublicacao.ToLower().StartsWith("produ") &&
                                                      (UsuarioLogado?.EhFuncionarioDoCrea ?? false) &&
                                                      UsuarioLogado?.GrupoPerfilID == EGrupoPerfil.DTI;
        }
        private VisualizarUsuarioViewModel ConfigurarParaVisualizar(VisualizarUsuarioViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("PessoaFisica"));
            return viewModel;
        }
    }
}