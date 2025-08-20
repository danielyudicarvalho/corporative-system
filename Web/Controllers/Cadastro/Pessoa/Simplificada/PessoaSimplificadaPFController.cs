namespace MVC.Controllers.Cadastro.Pessoa.Simplificada
{
    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Pessoa.Simplificada.PF;

    public partial class PessoaSimplificadaController
    {
        [PermissaoAcesso("InserirPF", controller)]
        public ActionResult InformarCpf()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Pessoa/Simplificada/PF/InformarCpf.cshtml");
        }
        [HttpPost]
        [PermissaoAcesso("InserirPF", controller)]
        public ActionResult InformarCpf(PessoaFisicaSimplificadaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _pessoaSimplificadaApp.ValidarCpfParaCadastro(viewModel.Cpf);

            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return View("~/Views/Cadastro/Pessoa/Simplificada/PF/InformarCpf.cshtml");
            }

            Cpf = viewModel.Cpf;
            return RedirectToAction("InserirPF");
        }

        [HttpGet, PermissaoAcesso("InserirPF", controller)]
        public ActionResult InserirPF()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PessoaFisicaSimplificadaViewModel { Cpf = Cpf };

            return View("~/Views/Cadastro/Pessoa/Simplificada/PF/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("InserirPF", controller)]
        public ActionResult InserirPF(PessoaFisicaSimplificadaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _pessoaSimplificadaApp.NovaPF(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Cadastro/Pessoa/Simplificada/PF/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("EditarPF", controller)]
        public ActionResult EditarPF(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _pessoaSimplificadaApp.ObterPFParaEdicao(id);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            Enderecos = viewModel.Enderecos;
            Telefones = viewModel.Telefones;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Cadastro/Pessoa/Simplificada/PF/Editar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("EditarPF", controller)]
        public ActionResult EditarPF(PessoaFisicaSimplificadaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Enderecos = Enderecos;
            viewModel.Telefones = Telefones;

            viewModel = _pessoaSimplificadaApp.EditarPF(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                LimparEnderecoTelefoneSessao();
                return RedirectToAction("Index");
            }

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Cadastro/Pessoa/Simplificada/PF/Editar.cshtml", viewModel);
        }

        private string Cpf
        {
            get
            {
                var t = TempData["CpfSimplificada"] as string ?? string.Empty;
                return t;
            }
            set { TempData["CpfSimplificada"] = value; }

        }
    }
}