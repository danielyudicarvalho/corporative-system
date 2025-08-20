namespace MVC.Controllers.Cadastro.Pessoa.Simplificada
{
    using Application.ViewModel.Cadastro.Pessoa.Simplificada;
    using Architecture;
    using System.Web.Mvc;

    public partial class PessoaSimplificadaController
    {
        [PermissaoAcesso("InserirPJ", controller)]
        public ActionResult InformarCnpj()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Pessoa/Simplificada/PJ/InformarCnpj.cshtml");
        }

        [PermissaoAcesso("InserirPJ", controller)]
        public ActionResult InserirPJ(string cnpj)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _pessoaSimplificadaApp.VerificaSeCnpjEstaValidoOuSeExistePessoaComCnpj(cnpj);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("InformarCnpj");
            }

            viewModel.Cnpj = cnpj;
            return View("~/Views/Cadastro/Pessoa/Simplificada/PJ/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("InserirPJ", controller)]
        public ActionResult InserirPJ(PessoaSimplificadaPJViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _pessoaSimplificadaApp.NovaPJ(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Cadastro/Pessoa/Simplificada/PJ/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("EditarPJ", controller)]
        public ActionResult EditarPJ(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _pessoaSimplificadaApp.ObterPJParaEditar(id);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            Enderecos = viewModel.Enderecos;
            Telefones = viewModel.Telefones;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Cadastro/Pessoa/Simplificada/PJ/Editar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("EditarPJ", controller)]
        public ActionResult EditarPJ(PessoaSimplificadaPJViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Enderecos = Enderecos;
            viewModel.Telefones = Telefones;
            viewModel = _pessoaSimplificadaApp.EditarPJ(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido)
            {
                LimparEnderecoTelefoneSessao();
                return RedirectToAction("Index");
            }

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Cadastro/Pessoa/Simplificada/PJ/Editar.cshtml", viewModel);
        }

        [PermissaoAcesso("VisualizarPJ", controller)]
        public ActionResult VisualizarPJ(int id)
        {
            return !UsuarioEstaLogado ? RedirectToAction("UsuarioNaoEstaLogado") : RedirectToAction("Visualizar", "PessoaJuridica", new { id });
        }
    }
}