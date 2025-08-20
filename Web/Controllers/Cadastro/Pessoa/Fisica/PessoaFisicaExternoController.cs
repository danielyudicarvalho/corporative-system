namespace MVC.Controllers.Cadastro.Pessoa.Fisica
{
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.Pessoa.Simplificada;
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.Cadastro.Pessoa.Fisica.Visualizar;
    using Application.ViewModel.Cadastro.Pessoa.Simplificada;
    using Application.ViewModel.Cadastro.Pessoa.Simplificada.PF;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Sessao;
    using System.Linq;
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Pessoa.Fisica;
    using MVC.Controllers.Cadastro.Componentes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.Autenticacao;

    [AllowAnonymous]
    public class PessoaFisicaExternoController : BaseController
    {
        private const string controller = "PessoaFisicaExterno";
        private readonly RegistroPessoaFisicaBusiness business;
        private readonly IOrgaoEmissorApplication orgaoEmissorApp;
        private readonly IMunicipioApplication municipioApp;
        private readonly IPessoaSimplificadaApplication pessoaSimplificadaApp;


        public PessoaFisicaExternoController(IOrgaoEmissorApplication orgaoEmissorApp, IMunicipioApplication municipioApp, IPessoaSimplificadaApplication pessoaSimplificadaApp)
        {
            this.orgaoEmissorApp = orgaoEmissorApp;
            this.municipioApp = municipioApp;
            business = new RegistroPessoaFisicaBusiness();
            this.pessoaSimplificadaApp = pessoaSimplificadaApp;
        }

        public ActionResult InformarCpf()
        {
            return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/InformarCpf.cshtml");
        }

        [HttpPost]
        public ActionResult InformarCpf(PessoaFisicaSimplificadaViewModel viewModel)
        {

            viewModel = pessoaSimplificadaApp.ValidarCpfParaCadastro(viewModel.Cpf);

            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/InformarCpf.cshtml");
            }

            Cpf = viewModel.Cpf;
            return RedirectToAction("InserirPF");
        }

        [HttpGet]
        public ActionResult InserirPF()
        {
            var viewModel = new PessoaFisicaSimplificadaViewModel { Cpf = Cpf, GerarUsuario = true };

            if (string.IsNullOrEmpty(viewModel.Cpf)) return RedirectToAction("Login", "Autenticacao");

            return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/InserirPF.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult InserirPF(PessoaFisicaSimplificadaViewModel viewModel)
        {
            var usuarioLogado = new UsuarioLogado();

            usuarioLogado.UsuarioID = 1;
            viewModel.GerarUsuario  = true;
            viewModel = pessoaSimplificadaApp.NovaPF(viewModel, usuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                AdicionarMensagem("Uma SENHA foi gerada pelo sistema e ENVIADA ao E-MAIL informado no cadastro.", ETipoMensagem.SUCESSO);
                EmiteMensagem();
                return RedirectToAction("Login", "Autenticacao");
            }

            return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/InserirPF.cshtml", viewModel);
        }

        [HttpGet]
        public ActionResult InserirPFGovBr()
        {
            var informacoesGovBr = (InformacoesGovBr)TempData["informacoesGovBr"];

            if (informacoesGovBr == null) return RedirectToAction("Login", "Autenticacao");

            var viewModel = new PessoaFisicaSimplificadaGovBrViewModel { Nome = informacoesGovBr.nome, Cpf  = informacoesGovBr.cpf, Email = informacoesGovBr.email };

            return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/InserirPFGovBr.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult InserirPFGovBr(PessoaFisicaSimplificadaGovBrViewModel viewModel)
        {
            var usuarioLogado = new UsuarioLogado();

            usuarioLogado.UsuarioID = 1;
            viewModel.GerarUsuario = true;
            viewModel = pessoaSimplificadaApp.NovaPFGovBr(viewModel, usuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                return RedirectToAction("Login", "Autenticacao");
            } 

            return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/InserirPFGovBr.cshtml", viewModel);
        }

        public ActionResult ObterEnderecoPorCep(string cep)
        {
            var viewModel = new EnderecoController().ObterEnderecoViewModel(cep);

            if (!viewModel.EhValido)
            {
                AdicionarMensagem(viewModel.Mensagem, ETipoMensagem.ERRO);
                return AlertErro(ObterMensagens());
            }

            return PartialView("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/Endereco/_ResultadoEndereco.cshtml", new PessoaSimplificadaViewModel { Endereco = viewModel });
        }

        public ActionResult ObterFormularioTelefone()
        {
            return PartialView("~/Views/Cadastro/Pessoa/Simplificada/Telefone/_Telefone.cshtml");
        }








        public ActionResult Registro()
        {
            return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/Registro.cshtml", new RegistroPessoaFisicaViewModel());
        }

        [HttpPost]
        public ActionResult Registro(RegistroPessoaFisicaViewModel viewModel)
        {
            business.ValidarRegistro(viewModel.CpfCnpj);
            if (business.EhValido)
            {
                Cpf = viewModel.CpfCnpj;
                return RedirectToAction("Inserir");
            }

            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/Registro.cshtml", viewModel);
        }


        [PermissaoAcesso("MeusDados", controller)]
        public ActionResult MeusDados()
        {
            var pessoa = business.Obter(UsuarioLogado.PessoaID);
            if (pessoa.SituacaoValorID != ESituacaoPessoa.PENDENTE) return RedirectToAction("Visualizar");

            TelefoneSessao.Sessao.Telefones = !pessoa.TelefonesValidos.Any() ? null : pessoa.TelefonesValidos.ToList();
            var viewModel = Mapper.Map<PessoaFisicaRegistroViewModel>((PessoaFisica)pessoa);
            TelefoneSessao.Sessao.Telefones = viewModel.TelefoneViewModel.Telefones;
            ConfigurarViewModel(ref viewModel);
            return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("MeusDados", controller)]
        public ActionResult MeusDados(PessoaFisicaRegistroViewModel viewModel)
        {
            if (UsuarioEstaLogado)
            {
                business.Entidade = Mapper.Map<PessoaFisica>(viewModel);
                business.Entidade.PessoaID = UsuarioLogado.PessoaID;
                business.Entidade.Telefones = TelefoneSessao.Sessao.Telefones;
                business.UsuarioLogado = UsuarioLogado;
                business.AtualizarMeusDados();
                EmiteMensagem(business.ObterMensagens());

                if (business.EhValido)
                {
                    TelefoneSessao.Sessao.Dispose();
                    return RedirectToAction("Index", "Home");
                }

                viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;
                TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
                ConfigurarViewModel(ref viewModel);
            }

            viewModel.PessoaID = UsuarioLogado.PessoaID;

            return View("~/Views/Cadastro/Pessoa/PessoaFisicaCadExterno/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("MeusDados", controller)]
        public ActionResult Visualizar()
        {
            var obj = (PessoaFisica)business.Obter(UsuarioLogado.PessoaID);
            var viewModel = Mapper.Map<VisualizarPessoaFisicaViewModel>(obj);
            return View("~/Views/Cadastro/Pessoa/PessoaFisica/Visualizar/Visualizar.cshtml", viewModel);
        }

        private void ConfigurarViewModel(ref PessoaFisicaRegistroViewModel viewModel)
        {
            viewModel.OrgaoEmissores = orgaoEmissorApp.ObterTodos();
            if (viewModel.UFNaturalidadeID.HasValue)
                viewModel.Municipios = municipioApp.ObterPorUFSelectListItens((EUF)viewModel.UFNaturalidadeID.Value).ToList();
        }
        private string Cpf
        {
            get
            {
                var t = TempData["CpfExterno"] as string ?? string.Empty;
                return t;
            }
            set { TempData["CpfExterno"] = value; }
        }
    }
}