namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional.Curriculo
{
    using Application.ViewModel.Cadastro.Curriculo.Inserir;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Autenticacao;
    using Business.Logic.Cadastro.Curriculo;
    using Business.Logic.Cadastro.ProfissionalSistema;
    using System;
    using System.Web.Helpers;
    using System.Web.Mvc;

    public partial class CurriculoProfissionalController : BaseController
    {
        private const string controller = "CurriculoProfissional";

        private CurriculoBusiness _business;
        private CurriculoBusiness business => _business ?? (_business = new CurriculoBusiness());

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private ProfissionalSistemaBusiness profissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private UrlCurriculoBusiness _urlCurriculoBusiness;
        private UrlCurriculoBusiness urlCurriculoBusiness => _urlCurriculoBusiness ?? (_urlCurriculoBusiness = new UrlCurriculoBusiness());

        private CursoCurriculoBusiness _cursoCurriculoBusiness;
        private CursoCurriculoBusiness cursoCurriculoBusiness => _cursoCurriculoBusiness ?? (_cursoCurriculoBusiness = new CursoCurriculoBusiness());

        private IdiomaCurriculoBusiness _idiomaCurriculoBusiness;
        private IdiomaCurriculoBusiness idiomaCurriculoBusiness => _idiomaCurriculoBusiness ?? (_idiomaCurriculoBusiness = new IdiomaCurriculoBusiness());

        private IdiomaBusiness _idiomaBusiness;
        private IdiomaBusiness idiomaBusiness => _idiomaBusiness ?? (_idiomaBusiness = new IdiomaBusiness());

        private UsuarioBusiness _usuarioBusiness;
        private UsuarioBusiness usuarioBusiness => _usuarioBusiness ?? (_usuarioBusiness = new UsuarioBusiness());

        private void CarregarInformacoesCurriculoViewModel(ref CurriculoViewModel viewModel)
        {
            var profissional = profissionalSistemaBusiness.Obter(UsuarioLogado.PessoaID);
            viewModel.ProfissionalSistema = profissional;
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var curriculo = business.ObterPorProfissional(UsuarioLogado.PessoaID);
            var viewModel = new CurriculoViewModel();

            if (curriculo != null) viewModel = Mapper.Map(curriculo, viewModel);

            CarregarInformacoesCurriculoViewModel(ref viewModel);
            return View("~/Views/Cadastro/Curriculo/Inserir/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(CurriculoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Domain.Logic.Entities.Cadastro.Curriculo.Curriculo>(viewModel);
            business.Salvar();
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido) return RedirectToAction("Index", "Home");

            CarregarInformacoesCurriculoViewModel(ref viewModel);
            return View("~/Views/Cadastro/Curriculo/Inserir/Inserir.cshtml", viewModel);
        }

        [AllowAnonymous]
        public ActionResult Visualizar(int id) // da ConsultaPublica
        {
            business.Entidade = new Domain.Logic.Entities.Cadastro.Curriculo.Curriculo() { CurriculoID = id };
            if (business.PodeVisualizarConsultaPublica()) return View("~/Views/Cadastro/Curriculo/Visualizar/VisualizarConsultaPublica.cshtml", business.Entidade);

            EmiteMensagem(business.ObterMensagens());
            business.Entidade = null;
            return View("~/Views/Cadastro/Curriculo/Visualizar/VisualizarConsultaPublica.cshtml", business.Entidade);
        }

        [AllowAnonymous]
        public ActionResult ObterFotoPerfilConsultaPublica(int curriculoID)
        {
            try
            {
                business.Entidade = new Domain.Logic.Entities.Cadastro.Curriculo.Curriculo() { CurriculoID = curriculoID };
                if (!business.PodeVisualizarConsultaPublica()) return File("~/Content/images/default_avatar_male.jpg", "image/jpg");

                var usuario = usuarioBusiness.ObterPorPessoaID(business.Entidade.ProfissionalSistemaID);
                var webImage = new WebImage(Configuracao.PathImagensUsuario + usuario.Img);
                return File(webImage.GetBytes(), webImage.ImageFormat);
            }
            catch (Exception)
            {
                return File("~/Content/images/default_avatar_male.jpg", "image/jpg");
            }
        }
    }
}