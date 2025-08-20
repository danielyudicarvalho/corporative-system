namespace MVC.Controllers.Cadastro.Pessoa.Fisica
{
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes;
    using Application.Interfaces.Modules.Cadastro;
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.Cadastro.Pessoa.Fisica.Visualizar;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Business.Logic.Cadastro;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Sessao;
    using System.Linq;
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Pessoa.Fisica;
    using Application.Interfaces.Modules.Cadastro.Calendario;
    public class PessoaFisicaController : BaseController
    {
        private const string controller = "PessoaFisica";
        private readonly PessoaFisicaBusiness business;
        private readonly IConsultaPessoaFisicaApplication consultaApp;
        private readonly IPessoaApplication pessoaApp;
        private readonly IPessoaFisicaApplication pessoaFisicaApp;
        private readonly ICalendarioApplication calendarioApp;
        private readonly IOrgaoEmissorApplication orgaoEmissorApp;
        private readonly IMunicipioApplication municipioApp;

        public PessoaFisicaController(IPessoaApplication pessoaApp, IPessoaFisicaApplication pessoaFisicaApp, ICalendarioApplication calendarioApp, IOrgaoEmissorApplication orgaoEmissorApp, IMunicipioApplication municipioApp, IConsultaPessoaFisicaApplication consultaApp)
        {
            this.pessoaApp = pessoaApp;
            this.pessoaFisicaApp = pessoaFisicaApp;
            this.calendarioApp = calendarioApp;
            this.orgaoEmissorApp = orgaoEmissorApp;
            this.municipioApp = municipioApp;
            this.consultaApp = consultaApp;
            business = new PessoaFisicaBusiness();

        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Cadastro/Pessoa/PessoaFisica/Index.cshtml", new PesquisaPessoaFisicaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        [LogAcesso]
        public ActionResult PesquisaPessoa(PesquisaPessoaFisicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Cadastro/Pessoa/PessoaFisica/_ResultadoPesquisa.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            TelefoneSessao.Sessao.Telefones = null;
            var viewModel = new PessoaFisicaViewModel { PaisNacionalidadeID = EPais.Brasil };
            ConfigurarViewModel(ref viewModel);
            return View("~/Views/Cadastro/Pessoa/PessoaFisica/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(PessoaFisicaViewModel viewModel)
        {
            if (UsuarioEstaLogado)
            {
                business.Entidade = Mapper.Map<PessoaFisica>(viewModel);
                business.Entidade.Telefones = TelefoneSessao.Sessao.Telefones;
                business.Salvar(UsuarioLogado);
                if (business.EhValido)
                {
                    TelefoneSessao.Sessao.Dispose();
                    return RedirectToAction("Index");
                }
            }

            ConfigurarViewModel(ref viewModel);
            viewModel.TelefoneViewModel.Telefones = business.Entidade.Telefones.ToList();
            TelefoneSessao.Sessao.Telefones = business.Entidade.Telefones.ToList();
            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Cadastro/Pessoa/PessoaFisica/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            var obj = (PessoaFisica)business.Obter(id);
            var viewModel = Mapper.Map<PessoaFisicaViewModel>(obj);
            TelefoneSessao.Sessao.Telefones = viewModel.TelefoneViewModel.Telefones;
            ConfigurarViewModel(ref viewModel);
            return View("~/Views/Cadastro/Pessoa/PessoaFisica/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(PessoaFisicaViewModel viewModel)
        {
            if (UsuarioEstaLogado)
            {
                business.Entidade = Mapper.Map<PessoaFisica>(viewModel);
                business.Entidade.Telefones = TelefoneSessao.Sessao.Telefones;
                business.UsuarioLogado = UsuarioLogado;
                business.Editar(pessoaApp);
                EmiteMensagem(business.ObterMensagens(), false);
                if (business.EhValido)
                {
                    TelefoneSessao.Sessao.Dispose();
                    return RedirectToAction("Index");
                }
            }

            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            ConfigurarViewModel(ref viewModel);
            return View("~/Views/Cadastro/Pessoa/PessoaFisica/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, PesquisaPessoaFisicaViewModel viewModel)
        {
            if (UsuarioEstaLogado)
            {
                business.Cancelar(id, UsuarioLogado);
                EmiteMensagem(business.ObterMensagens());
            }

            return RedirectToAction("PesquisaPessoa", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        [LogAcesso]
        public ActionResult Visualizar(int id)
        {
            var obj = (PessoaFisica)business.Obter(id);
            var viewModel = Mapper.Map<VisualizarPessoaFisicaViewModel>(obj);
            return View("~/Views/Cadastro/Pessoa/PessoaFisica/Visualizar/Visualizar.cshtml", viewModel);
        }

        private void ConfigurarViewModel(ref PessoaFisicaViewModel viewModel)
        {
            viewModel.OrgaoEmissores = orgaoEmissorApp.ObterTodos();
            if (viewModel.UFNaturalidadeID.HasValue)
                viewModel.Municipios = municipioApp.ObterPorUFSelectListItens(viewModel.UFNaturalidadeID.Value);
        }

        [HttpGet, PermissaoAcesso("AtualizarMeusDados", controller)]
        public ActionResult AtualizarMeusDados(string VoltarActionOrigem, string VoltarControllerOrigem)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado", "Autenticacao");

            var viewModel = pessoaFisicaApp.ObterParaAtualizarCadastro(UsuarioLogado);

            if (!viewModel.EhValido)
                return RedirectToAction(VoltarActionOrigem ?? "Index", VoltarControllerOrigem ??"Home");

            viewModel.Calendario = calendarioApp.ObterValidoPorTipoEPrefil(ETipoCalendario.Atualização_Cadastral,UsuarioLogado.PerfilID);

            viewModel.VoltarActionOrigem = VoltarActionOrigem;
            viewModel.VoltarControllerOrigem = VoltarControllerOrigem;
            TelefoneSessao.Sessao.Telefones = viewModel.TelefoneViewModel.Telefones;

            return View("~/Views/Cadastro/Pessoa/PessoaFisica/MeusDados.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("AtualizarMeusDados", controller)]
        public ActionResult AtualizarMeusDados(AtualizacaoCadastralPessoaFisicaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado", "Autenticacao");
            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;

            viewModel = pessoaFisicaApp.AtualizarCadastro(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                TelefoneSessao.Sessao.Dispose();
                return RedirectToAction(viewModel.VoltarActionOrigem ?? "Index", viewModel.VoltarControllerOrigem ?? "Home");
            }

            viewModel.Calendario = calendarioApp.ObterValidoPorTipoEPrefil(ETipoCalendario.Atualização_Cadastral, UsuarioLogado.PerfilID);
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            return View("~/Views/Cadastro/Pessoa/PessoaFisica/MeusDados.cshtml", viewModel);
        }

        [PermissaoAcesso("ContasBancarias", controller)]
        public ActionResult ContasBancarias(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return RedirectToAction("ContasBancarias", "ContaBancaria", new { id });
        }
    }
}