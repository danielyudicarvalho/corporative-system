namespace MVC.Controllers.Cadastro
{
    using Application.Interfaces.Modules.Cadastro;
    using Application.ViewModel.Cadastro.Restricao;
    using Architecture;
    using Domain.Logic.Entities;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes;
    using Application.Interfaces.Modules.Cadastro.Restricao;
    public class RestricaoController : BaseController
    {
        private const string controller = "Restricao";
        private readonly IValorApplication valorApp;
        private readonly IRestricaoApplication restricaoApp;
        private readonly ITituloProfissionalApplication tituloProfissionalApp;
        private readonly IPessoaApplication pessoaApp;
        private readonly IConsultaRestricaoApplication consultaApp;

        public RestricaoController(IValorApplication valorApp, IRestricaoApplication restricaoApp, ITituloProfissionalApplication tituloProfissionalApp, IPessoaApplication pessoaApp, IConsultaRestricaoApplication consultaApp)
        {
            this.valorApp = valorApp;
            this.restricaoApp = restricaoApp;
            this.tituloProfissionalApp = tituloProfissionalApp;
            this.pessoaApp = pessoaApp;
            this.consultaApp = consultaApp;
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Cadastro/Restricao/Index.cshtml", new PesquisaRestricaoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller), Tipos = valorApp.ObterPorTipo(ETipo.Tipo_Restrição) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult PesquisaMnt(PesquisaRestricaoViewModel viewModel)
        {
            ConfigurarPesquisa(ref viewModel);
            return PartialView("~/Views/Cadastro/Restricao/_ResultadoPesquisa.cshtml", viewModel);
        }

        private void ConfigurarPesquisa(ref PesquisaRestricaoViewModel viewModel)
        {
            consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterTitulos(string nome)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            if (!string.IsNullOrWhiteSpace(nome))
                retorno = tituloProfissionalApp.ObterPorNomeSelec2(nome);

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterPessoa(string nomeCpfCnpj)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            if (!string.IsNullOrWhiteSpace(nomeCpfCnpj))
                retorno = pessoaApp.ObterPessoasPorNomeCpfCnpjSelect2(new Select2Query { q = nomeCpfCnpj });

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            return View("~/Views/Cadastro/Restricao/Inserir.cshtml", new RestricaoViewModel { TiposValores = valorApp.ObterPorTipo(ETipo.Tipo_Restrição) });
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(RestricaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = anexo;
            viewModel = restricaoApp.Inserir(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            viewModel.TiposValores = valorApp.ObterPorTipo(ETipo.Tipo_Restrição);

            if (viewModel.PessoaID.HasValue)
                viewModel.Pessoas = pessoaApp.ObterPessoaPorIDSelectList(viewModel.PessoaID.Value).ToList();

            if (viewModel.TituloProfissionalID.HasValue)
                viewModel.Titulos = tituloProfissionalApp.ObterAtivosSelectListItens();

            return View("~/Views/Cadastro/Restricao/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Finalizar", controller)]
        public ActionResult Finalizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = restricaoApp.ObterPorID(id);
            if (!viewModelVisualizar.EhValido)
            {
                EmiteMensagem(viewModelVisualizar.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = new FinalizarRestricaoViewModel { RestricaoID = id, Restricao = viewModelVisualizar };

            return PartialView("~/Views/Cadastro/Restricao/_FinalizarModal.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Finalizar", controller)]
        public ActionResult Finalizar(FinalizarRestricaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = restricaoApp.Finalizar(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            var vw = new PesquisaRestricaoViewModel { RestricaoID = viewModel.RestricaoID, PaginaAtual = 1 };
            ConfigurarPesquisa(ref vw);
            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Cadastro/Restricao/_ResultadoPesquisa.cshtml", vw);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = restricaoApp.ObterParaEditar(id);

            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel.TiposValores = valorApp.ObterPorTipo(ETipo.Tipo_Restrição);

            if (viewModel.PessoaID.HasValue)
                viewModel.Pessoas = pessoaApp.ObterPessoaPorIDSelectList(viewModel.PessoaID.Value).ToList();

            if (viewModel.TituloProfissionalID.HasValue)
                viewModel.Titulos = tituloProfissionalApp.ObterAtivosSelectListItens();

            return View("~/Views/Cadastro/Restricao/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(RestricaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = anexo;
            viewModel = restricaoApp.Editar(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            viewModel.TiposValores = valorApp.ObterPorTipo(ETipo.Tipo_Restrição);

            if (viewModel.PessoaID.HasValue)
                viewModel.Pessoas = pessoaApp.ObterPessoaPorIDSelectList(viewModel.PessoaID.Value).ToList();

            if (viewModel.TituloProfissionalID.HasValue)
                viewModel.Titulos = tituloProfissionalApp.ObterAtivosSelectListItens();

            return View("~/Views/Cadastro/Restricao/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(PesquisaRestricaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var retorno = restricaoApp.Cancelar(viewModel.RestricaoID ?? 0, UsuarioLogado);
            EmiteMensagem(retorno.ObterMensagens());
            viewModel.RestricaoID = null;
            ConfigurarPesquisa(ref viewModel);

            return PartialView("~/Views/Cadastro/Restricao/_ResultadoPesquisa.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult Upload()
        {
            var arquivos = Request.Files;
            if (arquivos != null && arquivos.Count > 0)
            {
                var arquivo = arquivos[0];
                if (arquivo != null)
                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }
                        var nomes = arquivo.FileName.Split('\\');
                        anexo = (new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() });
                    }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult RemoverAnexos()
        {
            anexo = null;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = restricaoApp.ObterPorID(id);

            if (viewModel.EhValido)
                return View("~/Views/Cadastro/Restricao/Visualizar.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        private NovoAnexoViewModel anexo
        {
            get
            {
                var anx = TempData["AnexoRestricao"];
                return (anx != null ? (NovoAnexoViewModel)TempData["AnexoRestricao"] : null);
            }
            set { TempData["AnexoRestricao"] = value; }
        }
    }
}