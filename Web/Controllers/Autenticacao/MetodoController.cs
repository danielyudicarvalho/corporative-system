namespace MVC.Controllers.Autenticacao
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.ViewModel.Autenticacao.Metodo;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Web.Mvc;

    [Authorize]
    public partial class MetodoController : BaseController
    {
        private const string _controller = "Metodo";
        private readonly MetodoBusiness _business;
        private readonly IMetodoApplication _metodoApp;

        public MetodoController(IMetodoApplication metodoApp)
        {
            _business = new MetodoBusiness();
            _metodoApp = metodoApp;
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Autenticacao/Metodo/Inserir.cshtml", new MetodoViewModel { Modulos = _business.ObterModulos(), Metodos = _business.ObterMetodosPai() });
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Inserir(MetodoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (ModelState.IsValid)
            {
                _business.Entidade = Mapper.Map<Metodo>(viewModel);
                _business.Inserir(UsuarioLogado);
                EmiteMensagem(_business.ObterMensagens());
                if (_business.EhValido) return RedirectToAction("Index");
            }

            viewModel.Modulos = _business.ObterModulos();
            viewModel.Metodos = _business.ObterMetodosPai();
            return View("~/Views/Autenticacao/Metodo/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", _controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.Obter(id);
            var viewModel = Mapper.Map<MetodoViewModel>(_business.Entidade);
            viewModel.Modulos = _business.ObterModulos();
            viewModel.Metodos = _business.ObterMetodosPai();
            return View("~/Views/Autenticacao/Metodo/Editar.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", _controller)]
        public ActionResult Cancelar(int id, PesquisaMetodoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.Cancelar(id, UsuarioLogado);
            EmiteMensagem(_business.ObterMensagens());
            return PartialView("~/Views/Autenticacao/Metodo/Manutencao/_ResultadoPesquisaMetodoMnt.cshtml", Pesquisa(viewModel));
        }

        [HttpPost, PermissaoAcesso("Editar", _controller)]
        public ActionResult Editar(MetodoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (ModelState.IsValid)
            {
                _business.Entidade = Mapper.Map<Metodo>(viewModel);
                _business.Editar(UsuarioLogado);
                EmiteMensagem(_business.ObterMensagens());
                if (_business.EhValido) return RedirectToAction("Index");
            }

            viewModel.Modulos = _business.ObterModulos();
            viewModel.Metodos = _business.ObterMetodosPai();
            return View("~/Views/Autenticacao/Metodo/Editar.cshtml", viewModel);
        }
    }
}