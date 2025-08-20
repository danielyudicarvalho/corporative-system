namespace MVC.Controllers.Autenticacao
{
    using Application.Interfaces.Modules.Cadastro.Calendario;
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Eleicao;
    using Application.Interfaces.Modules.SistemaLegado.Portal;
    using Application.ViewModel.Autenticacao;
    using Application.ViewModel.Autenticacao.Usuario;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Autenticacao;
    using Business.Logic.Cadastro;
    using Business.Logic.Cadastro.Avaliacao;
    using Business.Logic.Cadastro.EmpresaSistema;
    using Business.Logic.Cadastro.ProfissionalSistema;
    using Business.Logic.Cadastro.RenovacaoTerco;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.Autenticacao;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Security;
    using System;

    public partial class AutenticacaoController : BaseController
    {
        private readonly UsuarioBusiness _usuarioBusiness;
        private readonly CalendarioRenovacaoTercoBusiness _calendarioRenovacaoTercoBusiness;
        private readonly OpcaoProfissionalRenovacaoTercoBusiness _opcaoProfissionalRenovacaoTercoBusiness;
        private readonly IVersaoApplication _versaoApp;
        private readonly IUsuarioPortalLegadoApplication _usuarioPortalLegadoApp;
        private readonly ICalendarioEleitoralApplication _calendarioEleitoralApp;
        private readonly IUsuarioApplication _usuarioApp;
        private readonly ICalendarioApplication _calendarioApp;
        private readonly IUsuarioAcessoGovBrApplication _usuarioGovBrApp;


        public AutenticacaoController(IVersaoApplication versaoApp, IUsuarioPortalLegadoApplication usuarioPortalLegadoApp, ICalendarioEleitoralApplication calendarioEleitoralApp,
            IUsuarioApplication usuarioApp, ICalendarioApplication calendarioApp, IUsuarioAcessoGovBrApplication usuarioGovBrApp)
        {
            _versaoApp = versaoApp;
            _usuarioPortalLegadoApp = usuarioPortalLegadoApp;
            _calendarioEleitoralApp = calendarioEleitoralApp;
            _usuarioApp = usuarioApp;
            _calendarioApp = calendarioApp;
            _usuarioGovBrApp = usuarioGovBrApp;
            _usuarioBusiness = new UsuarioBusiness();
            _calendarioRenovacaoTercoBusiness = new CalendarioRenovacaoTercoBusiness();
            _opcaoProfissionalRenovacaoTercoBusiness = new OpcaoProfissionalRenovacaoTercoBusiness();
        }

        [AllowAnonymous]
        public ActionResult Manutencao()
        {
            if (_versaoApp.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Index", "Home");

            return View();
        }

        [AllowAnonymous]
        public ActionResult Login()
        {
            if (!_versaoApp.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao");

            UrlRetorno = Request.QueryString["returnUrl"];
            return View();
        }

        /// <summary>
        /// Autentica o usuário
        /// </summary>
        [HttpPost, AllowAnonymous, ValidateInput(false)]
        public ActionResult Login(AutenticacaoViewModel vm)
        {
            vm.Senha = !string.IsNullOrEmpty(vm.Senha) ? Util.Md5.Codifique(vm.Senha) : string.Empty;
            vm.Cpf = vm.Cpf.RemoveMascara();
            _usuarioBusiness.Obter(vm.Cpf, vm.Senha);

            if (_usuarioBusiness.EhValido)
            {
                TempData["usuario"] = _usuarioBusiness.Entidade;
                return RedirectToAction("ConfigurarUsuarioLogado");
            }

            EmiteMensagem(_usuarioBusiness.ObterMensagens());
            return View();
        }

        [HttpGet, AllowAnonymous]
        public ActionResult ConfigurarUsuarioLogado()
        {
            var entidade = (Usuario)TempData["usuario"];

            if (entidade == null) return null;

            var usuario = Mapper.Map<UsuarioLogado>(entidade);

            usuario.Ip = ObterIP();

            if (TempData["informacoesGovBr"] != null) usuario.UsuarioAcessoGovBrID = Guid.Parse(((InformacoesGovBr)TempData["informacoesGovBr"]).jti);

            if (Session != null) Autenticar(new SessaoWeb(Session, usuario, _versaoApp.ObterUltimaVersaoAtivaPorTipo(ETipoVersao.VERSÃO_DO_SISTEMA)));

            FormsAuthentication.SetAuthCookie(usuario.Email, false);
            UrlRetorno = UrlRetorno;

            if (!AutenticacaoCookie.AutenticarUsuarioCookie(usuario)) return RedirectToAction("EscolhaGrupoAcessoPerfil");

            if (usuario.UsuarioAcessoGovBrID.HasValue || !entidade.DeveTrocarSenha()) return RedirectToAction("EscolhaGrupoAcessoPerfil");

            TempData["UsuarioID"] = usuario.UsuarioID;
            return RedirectToAction("AlterarSenha", "Usuario");
        }


        /// <summary>
        /// Efetua LogOff
        /// </summary>
        public ActionResult LogOff()
        {
            FormsAuthentication.SignOut();
            AutenticacaoCookie.DesautenticarCookie();
            AplicacaoWeb.Desautenticar(UsuarioLogado);

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// 
        /// </summary>
        [AllowAnonymous]
        public ActionResult SessaoExpirada()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        [AllowAnonymous]
        public ActionResult AcessoNegado()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult SistemaEmManutencao()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Cadastro()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult CadastroPessoaSimplificada()
        {
            return View();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Authorize]
        public ActionResult EscolhaGrupoAcessoPerfil()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado");

            if (UsuarioLogado.GrupoAcessos.Count == 1)
            {
                var grupoAcessoPerfil = UsuarioLogado.GrupoAcessos.First();

                var vmAcesso = _usuarioApp.ValidarAcesso(grupoAcessoPerfil.GrupoAcessoPerfilID, UsuarioLogado);

                if (!vmAcesso.EhValido)
                {
                    EmiteMensagem(vmAcesso.ObterMensagens());
                    return RedirectToAction("Login");
                }


                _usuarioApp.AdicionarHistoricoLogin(new AdicionarUsuarioHistoricoLoginViewModel { UsuarioID = UsuarioLogado.UsuarioID, GrupoAcessoPerfilID = grupoAcessoPerfil.GrupoAcessoPerfilID, Ip = UsuarioLogado.Ip, UsuarioAcessoGovBrID = UsuarioLogado.UsuarioAcessoGovBrID });
                AdicionarHistoricoUsuarioAcessoGovBr();

                UsuarioLogado.ConfigurarGrupoAcesso(grupoAcessoPerfil);               
                UsuarioLogado.PessoaAreas = new PessoaAreaBusiness().ObterPorPessoa(UsuarioLogado.PessoaID).ToList();

                CarregaEmpresaProfissionalSistema();
                //carregar o menu e redirecionar a home/index
                CarregarMenuSession(grupoAcessoPerfil.Perfil);
                return RedirectToAction("AcaoDeRedirecionamento");
            }

            var viewModel = new GrupoAcessoViewModel { GrupoAcesos = UsuarioLogado.GrupoAcessos.Select(x => x.GrupoAcesso).Distinct().ToList() };
            UrlRetorno = UrlRetorno;

            if (viewModel.GrupoAcesos.Any()) return View(viewModel);

            return RedirectToAction("AcessoNegado");
        }

        /// <summary>
        /// 
        /// </summary>
        [HttpPost, Authorize]
        public ActionResult EscolhaGrupoAcessoPerfil(GrupoAcessoViewModel viewModel)
        {
            UrlRetorno = UrlRetorno;

            if (UsuarioEstaLogado && ModelState.IsValid)
            {
                var grupoAcessoPerfil = UsuarioLogado.GrupoAcessos.SingleOrDefault(x => x.GrupoAcessoID == viewModel.GrupoAcessoID && x.PerfilID == viewModel.PerfilID);
                if (grupoAcessoPerfil == null) return RedirectToAction("AcaoDeRedirecionamento");

                
                var vmAcesso = _usuarioApp.ValidarAcesso(grupoAcessoPerfil.GrupoAcessoPerfilID, UsuarioLogado);
                if (!vmAcesso.EhValido)
                {
                    EmiteMensagem(vmAcesso.ObterMensagens());
                    return RedirectToAction("EscolhaGrupoAcessoPerfil");
                }


                _usuarioApp.AdicionarHistoricoLogin(new AdicionarUsuarioHistoricoLoginViewModel { UsuarioID = UsuarioLogado.UsuarioID, GrupoAcessoPerfilID = grupoAcessoPerfil.GrupoAcessoPerfilID, Ip = UsuarioLogado.Ip, UsuarioAcessoGovBrID = UsuarioLogado.UsuarioAcessoGovBrID });
                AdicionarHistoricoUsuarioAcessoGovBr();

                UsuarioLogado.ConfigurarGrupoAcesso(grupoAcessoPerfil);                
                UsuarioLogado.PessoaAreas = new PessoaAreaBusiness().ObterPorPessoa(UsuarioLogado.PessoaID).ToList();

                CarregaEmpresaProfissionalSistema();

                if (grupoAcessoPerfil.Perfil != null)
                {
                    //carregar o menu e redirecionar a home/index
                    CarregarMenuSession(grupoAcessoPerfil.Perfil);
                    return RedirectToAction("AcaoDeRedirecionamento");
                }

                AdicionarMensagem("Não foi possível carregar o perfil do usuário!", ETipoMensagem.ERRO);
                EmiteMensagem();
                return RedirectToAction("EscolhaGrupoAcessoPerfil");

            }

            AdicionarMensagem("Você deve escolher um perfil para acessar o sistema!", ETipoMensagem.AVISO);
            EmiteMensagem();
            return RedirectToAction("EscolhaGrupoAcessoPerfil");
        }

        [Authorize]
        public ActionResult AcaoDeRedirecionamento()
        {
            if (ExisteEnquete()) return RedirectToAction("Responder", "Enquete");

            if (DeveRealizarOpcaoRenovacaoTerco()) return RedirectToAction("OpcaoRenovacaoTerco", "OpcaoProfissionalRenovacaoTerco");

            if (_calendarioEleitoralApp.ProfissionalDeveRealizarOpcaoDeLocalDevotacao(UsuarioLogado)) return RedirectToAction("Index", "OpcaoLocalVotacao");

            if (ExisteAvaliacaoPendente()) return RedirectToAction("Index", "AvaliacaoPessoa");           


            var viewModel = _calendarioApp.ObterValidoParaAtualizacaoCadastralNaoRespondido(UsuarioLogado);

            var url = viewModel?.ObterPorPerfilID(UsuarioLogado.PerfilID);

            if (url != null)
                return RedirectToAction(url.Acao, url.Controle);

            return Redirect(UrlRetorno);
        }

        [Authorize]
        public ActionResult PesquisarPerfisParaUsuario(int grupoAcessoID)
        {
            var perfis = UsuarioLogado.GrupoAcessos.Where(x => x.GrupoAcessoID == grupoAcessoID).Select(x => x.Perfil);

            if (HttpContext.Request.IsAjaxRequest()) return Json(perfis.AsEnumerable().Select(p => new Select2 { text = p.Nome, id = p.PerfilID }), JsonRequestBehavior.AllowGet);

            return RedirectToAction("AcessoNegado");
        }

        [AllowAnonymous]
        public ActionResult RecuperarSenha()
        {
            return View(new RecuperarSenhaViewModel());
        }

        /// <summary>
        /// Recupera a senha do usuário. Recebe um e-mail para recuperar a senha
        /// </summary>
        [HttpPost, AllowAnonymous]
        public ActionResult RecuperarSenha(RecuperarSenhaViewModel viewModel)
        {
            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.Ip = ObterIP();
            viewModel = _usuarioApp.SolicitarRecuperacaoDeSenha(viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido)
                return RedirectToAction("Login", "Autenticacao");

            return View(viewModel);
        }

        [AllowAnonymous]
        public ActionResult EsqueciASenha(string token)
        {
            _usuarioBusiness.RedefinirSenha(token);
            if (_usuarioBusiness.EhValido)
            {
                if (!new EnviarEmail().EnviarEmailSenha(_usuarioBusiness.Entidade, false))
                {
                    AdicionarMensagem("Não foi possível enviar a nova senha!", ETipoMensagem.ERRO);
                }
            }

            EmiteMensagem(_usuarioBusiness.ObterMensagens());
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Autenticar(SessaoWeb sessaoWeb)
        {
            AplicacaoWeb.Autenticar(sessaoWeb);
        }

        /// <summary>
        /// 
        /// </summary>
        internal void CarregarMenuSession(Perfil perfil)
        {
            if (perfil == null) return;

            UsuarioLogado.PerfilID = perfil.PerfilID;
            UsuarioLogado.PerfilNome = perfil.Nome;
            UsuarioLogado.GrupoPerfilID = perfil.GrupoPerfilID;
            UsuarioLogado.Menu = perfil.MetodosAtivos.Select(x => x.Metodo).ToList();
            UsuarioLogado.MenuAcessoRapido = perfil.MetodosAtivos.Where(menu => menu.AcessoRapido).Select(x => x.Metodo).ToList();

            if (perfil.ModulosAcessoRapido.Any())
                UsuarioLogado.ModulosAcessoRapido = perfil.MetodosAtivos.Where(menu => perfil.ModulosAcessoRapido.Any(modulo => modulo.ModuloID == menu.Metodo.ModuloID)).Select(x => x.Metodo).ToList();
        }

        private void CarregaEmpresaProfissionalSistema()
        {
            var profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
            var prof = profissionalSistemaBusiness.Obter(UsuarioLogado.PessoaID);
            if (prof != null)
            {
                UsuarioLogado.ConfigurarProfissional(prof);
                UsuarioLogado.PossuiUsuarioPortalLegado = _usuarioPortalLegadoApp.Existe(prof.Cpf);
            }

            if (UsuarioLogado.PessoaJuridicaID == null) return;
            var empresaSistemaBusiness = new EmpresaSistemaBusiness();
            var empresa = empresaSistemaBusiness.Obter(UsuarioLogado.PessoaJuridicaID.Value);
            if (empresa == null) return;

            UsuarioLogado.ConfigurarEmpresa(empresa);
        }
        private bool ExisteEnquete()
        {
            return new EnqueteBusiness { UsuarioLogado = UsuarioLogado }.ExisteEnqueteParaUsuarioLogado();
        }
        private bool ExisteAvaliacaoPendente()
        {
            return UsuarioLogado.EhFuncionarioDoCrea && new AvaliacaoPessoaBusiness().ExisteAvaliacaoPendente(UsuarioLogado.PessoaID);
        }
        private bool DeveRealizarOpcaoRenovacaoTerco()
        {
            _calendarioRenovacaoTercoBusiness.PodeRealizarOpcaoRenovacaoTerco(UsuarioLogado);
            if (!_calendarioRenovacaoTercoBusiness.EhValido) return false;

            var calendarioOpcaoTitulo = _calendarioRenovacaoTercoBusiness.ObterCalendarioAtivoOpcaoTitulo(UsuarioLogado.PessoaID);
            if (calendarioOpcaoTitulo != null && !_opcaoProfissionalRenovacaoTercoBusiness.OptouPeloTituloPorCalendario(UsuarioLogado.PessoaID, calendarioOpcaoTitulo.CalendarioRenovacaoTercoID))
                return true;

            var calendarioOpcaoEntidadeClasse = _calendarioRenovacaoTercoBusiness.ObterCalendarioAtivoOpcaoEntidadeClasse(UsuarioLogado.PessoaID);
            if (calendarioOpcaoEntidadeClasse != null && !_opcaoProfissionalRenovacaoTercoBusiness.OptouPelaEntidadeClassePorCalendario(UsuarioLogado.PessoaID, calendarioOpcaoEntidadeClasse.CalendarioRenovacaoTercoID))
                return true;

            return false;
        }
        private string UrlRetorno
        {
            get { return TempData["UrlRetorno"] == null ? "/Home/Index" : TempData["UrlRetorno"] as string; }
            set { TempData["UrlRetorno"] = value; }
        }

        private void AdicionarHistoricoUsuarioAcessoGovBr()
        {
            if (TempData["informacoesGovBr"] != null && UsuarioLogado.UsuarioAcessoGovBrID != null)
            {
                UsuarioAcessoGovBr usuarioAcessoGovBr   = new UsuarioAcessoGovBr();

                usuarioAcessoGovBr.UsuarioAcessoGovBrID = Guid.Parse(((InformacoesGovBr)TempData["informacoesGovBr"]).jti);
                usuarioAcessoGovBr.IdToken   = (((InformacoesGovBr)TempData["informacoesGovBr"]).idToken);
                usuarioAcessoGovBr.UsuarioID = UsuarioLogado.UsuarioID;
                usuarioAcessoGovBr.DataCadastro = DateTime.Now;

                _usuarioGovBrApp.AdicionarUsuarioAcessoGovBr(usuarioAcessoGovBr, UsuarioLogado);
                TempData["informacoesGovBr"] = null;
            }
        }
    }
}