using Application.ViewModel.Cadastro.Componentes.Telefone;

namespace MVC.Controllers.Cadastro.Instituicao
{
    using Architecture;
    using Commons.Util;
    using System.Linq;
    using System.Web.Mvc;
    using System.Collections.Generic;
    using global::AutoMapper;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities.Cadastro;

    public partial class InstituicaoCampusController
    {
        private TelefoneBusiness _telefoneBusiness;
        private TelefoneBusiness telefoneBusiness => _telefoneBusiness ?? (_telefoneBusiness = new TelefoneBusiness());

        [PermissaoAcesso("Index", controller)]
        public ActionResult AdicionarTelefone(TelefoneViewModel vm)
        {
            if (Telefones.Any(c => c.Numero == vm.Numero && c.TipoTelefoneValorID == vm.TipoTelefoneValorID))
                return AlertErro(new List<Mensagem> { new Mensagem("Telefone já adicionado!", ETipoMensagem.INFORMATIVO) });

            telefoneBusiness.Entidade = Mapper.Map<Telefone>(vm);
            telefoneBusiness.Validar();

            if (!telefoneBusiness.EhValido)
                return AlertErro(telefoneBusiness.ObterMensagens());

            Telefones.Add(vm);
            AdicionarMensagem($"Telefone <strong>{vm.Numero}</strong> foi adicionado com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return PartialView("~/Views/Cadastro/InstituicaoCampus/Telefone/_Telefones.cshtml", Telefones);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult RemoverTelefone(TelefoneViewModel vm)
        {
            if (Telefones.All(c => c.Numero != vm.Numero && c.TipoTelefoneValorID == vm.TipoTelefoneValorID))
                return AlertErro(new List<Mensagem> { new Mensagem("Telefone não encontrado!", ETipoMensagem.INFORMATIVO) });

            Telefones.Remove(Telefones.FirstOrDefault(c => c.Numero == vm.Numero && c.TipoTelefoneValorID == vm.TipoTelefoneValorID));
            AdicionarMensagem($"Telefone <strong>{vm.Numero}</strong> foi removido com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return PartialView("~/Views/Cadastro/InstituicaoCampus/Telefone/_Telefones.cshtml", Telefones);
        }

        [PermissaoAcesso("Index", controller)]
        public PartialViewResult CarregarTelefone()
        {
            return PartialView("~/Views/Cadastro/InstituicaoCampus/Telefone/_Telefone.cshtml");
        }

        private List<TelefoneViewModel> Telefones
        {
            get
            {
                var lista = Session["TelefonesInstituicao"] as List<TelefoneViewModel>;
                if (lista == null)
                {
                    lista = new List<TelefoneViewModel>();
                    Session["TelefonesInstituicao"] = lista;
                }

                return lista;
            }
            set { Session["TelefonesInstituicao"] = value; }
        }
    }
}