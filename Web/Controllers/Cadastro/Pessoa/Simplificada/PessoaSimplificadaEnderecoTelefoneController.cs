namespace MVC.Controllers.Cadastro.Pessoa.Simplificada
{
    using Application.ViewModel.Cadastro.Componentes.Endereco;
    using Application.ViewModel.Cadastro.Componentes.Telefone;
    using Application.ViewModel.Cadastro.Pessoa.Simplificada;
    using Architecture;
    using Commons.Util;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Componentes;
    using System;
    public partial class PessoaSimplificadaController
    {
        [PermissaoAcesso("ExcluirEndereco", controller)]
        public ActionResult ExcluirEndereco(Guid guid)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = Enderecos.FirstOrDefault(x => x.Guid == guid);
            if (endereco != null)
            {
                Enderecos.Remove(endereco);
                EmiteMensagem(new List<Mensagem> { new Mensagem("Endereço removido com sucesso!", ETipoMensagem.SUCESSO) },true);
            }
            else
                EmiteMensagem(new List<Mensagem> { new Mensagem("Não foi possível remover o endereço!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) },true);

            return PartialView("~/Views/Cadastro/Pessoa/Simplificada/Endereco/_Enderecos.cshtml", new PessoaSimplificadaViewModel { Enderecos = Enderecos, PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("InserirEndereco", controller)]
        public ActionResult InserirEndereco(EnderecoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            
            Enderecos.Add(viewModel);
            EmiteMensagem(new List<Mensagem> { new Mensagem("Endereco adicionado com sucesso!", ETipoMensagem.SUCESSO) },true);
            return PartialView("~/Views/Cadastro/Pessoa/Simplificada/Endereco/_Enderecos.cshtml", new PessoaSimplificadaViewModel { Enderecos = Enderecos, PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("ExcluirTelefone", controller)]
        public ActionResult ExcluirTelefone(Guid guid)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var telefone = Telefones.FirstOrDefault(x => x.Guid == guid);
            if (telefone != null)
            {
                Telefones.Remove(telefone);
                EmiteMensagem(new List<Mensagem> { new Mensagem("Telefone removido com sucesso!", ETipoMensagem.SUCESSO) },true);
            }
            else
                EmiteMensagem(new List<Mensagem> { new Mensagem("Não foi possível remover o telefone!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) },true);

            return PartialView("~/Views/Cadastro/Pessoa/Simplificada/Telefone/_Telefones.cshtml", new PessoaSimplificadaViewModel { Telefones = Telefones, PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("InserirTelefone", controller)]
        public ActionResult InserirTelefone(TelefoneViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            
            Telefones.Add(viewModel);
            EmiteMensagem(new List<Mensagem> { new Mensagem("Telefone adicionado com sucesso!", ETipoMensagem.SUCESSO) },true);
            return PartialView("~/Views/Cadastro/Pessoa/Simplificada/Telefone/_Telefones.cshtml", new PessoaSimplificadaViewModel { Telefones = Telefones, PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("InserirEndereco", controller)]
        public ActionResult ObterEnderecoPorCep(string cep)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new EnderecoController().ObterEnderecoViewModel(cep);

            if (!viewModel.EhValido)
            {
                AdicionarMensagem(viewModel.Mensagem,ETipoMensagem.ERRO);
                return AlertErro(ObterMensagens());
            }

            return PartialView("~/Views/Cadastro/Pessoa/Simplificada/Endereco/_ResultadoEndereco.cshtml", new PessoaSimplificadaViewModel { Endereco = viewModel });
        }

        [PermissaoAcesso("InserirTelefone", controller)]
        public ActionResult ObterFormularioTelefone()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Cadastro/Pessoa/Simplificada/Telefone/_Telefone.cshtml");
        }

        private void LimparEnderecoTelefoneSessao()
        {
            Enderecos = null;
            Telefones = null;
        }

        private List<TelefoneViewModel> Telefones
        {
            get
            {
                var lista = Session["TelefonesPessoaSimplificada"] as List<TelefoneViewModel>;
                if (lista == null)
                {
                    lista = new List<TelefoneViewModel>();
                    Session["TelefonesPessoaSimplificada"] = lista;
                }

                return lista;
            }
            set { Session["TelefonesPessoaSimplificada"] = value; }
        }
        private List<EnderecoViewModel> Enderecos
        {
            get
            {
                var lista = Session["EnderecosPessoaSimplificada"] as List<EnderecoViewModel>;
                if (lista == null)
                {
                    lista = new List<EnderecoViewModel>();
                    Session["EnderecosPessoaSimplificada"] = lista;
                }

                return lista;
            }
            set { Session["EnderecosPessoaSimplificada"] = value; }
        }
    }
}