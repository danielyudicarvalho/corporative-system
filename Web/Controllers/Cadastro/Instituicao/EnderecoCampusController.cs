using Application.ViewModel.Cadastro.Componentes.Endereco;

namespace MVC.Controllers.Cadastro.Instituicao
{
    using Architecture;
    using Commons.Util;
    using System.Linq;
    using System.Web.Mvc;
    using System.Collections.Generic;
    using Componentes;
    using global::AutoMapper;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities.Cadastro;

    public partial class InstituicaoCampusController
    {
        private EnderecoBusiness _enderecoBusiness;
        private EnderecoBusiness enderecoBusiness => _enderecoBusiness ?? (_enderecoBusiness = new EnderecoBusiness());

        [PermissaoAcesso("Index", controller)]
        public ActionResult AdicionarEndereco(EnderecoViewModel vm)
        {
            if (Enderecos.Any(c => c.Cep == vm.Cep && c.Numero == vm.Numero))
                return AlertErro(new List<Mensagem> { new Mensagem("Endereco já adicionado!", ETipoMensagem.INFORMATIVO) });

            enderecoBusiness.Entidade = Mapper.Map<Endereco>(vm);
            enderecoBusiness.Validar();

            if (!enderecoBusiness.EhValido)
                return AlertErro(enderecoBusiness.ObterMensagens());

            Enderecos.Add(vm);
            AdicionarMensagem($"Endereco <strong>{vm.Cep}</strong> foi adicionado com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return PartialView("~/Views/Cadastro/InstituicaoCampus/Endereco/_Enderecos.cshtml", Enderecos);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult RemoverEndereco(EnderecoViewModel vm)
        {
            if (Enderecos.All(c => c.Cep != vm.Cep && c.Numero == vm.Numero))
                return AlertErro(new List<Mensagem> { new Mensagem("Endereco não encontrado!", ETipoMensagem.INFORMATIVO) });

            Enderecos.Remove(Enderecos.FirstOrDefault(c => c.Cep == vm.Cep && c.Numero == vm.Numero));
            AdicionarMensagem($"Endereco <strong>{vm.Cep}</strong> foi removido com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return PartialView("~/Views/Cadastro/InstituicaoCampus/Endereco/_Enderecos.cshtml", Enderecos);
        }

        [PermissaoAcesso("Index", controller)]
        public PartialViewResult ObterEndereco(string cep)
        {
            EnderecoViewModel endereco = new EnderecoController().ObterEnderecoViewModel(cep.RemoveMascara());
            return PartialView("~/Views/Cadastro/InstituicaoCampus/Endereco/_Endereco.cshtml", endereco);
        }

        private List<EnderecoViewModel> Enderecos
        {
            get
            {
                var lista = Session["EnderecosInstituicao"] as List<EnderecoViewModel>;
                if (lista == null)
                {
                    lista = new List<EnderecoViewModel>();
                    Session["EnderecosInstituicao"] = lista;
                }

                return lista;
            }
            set { Session["EnderecosInstituicao"] = value; }
        }
    }
}