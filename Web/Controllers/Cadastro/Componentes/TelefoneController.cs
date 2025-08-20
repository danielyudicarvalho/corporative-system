namespace MVC.Controllers.Cadastro.Componentes
{
    using Business.Logic.Cadastro;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Architecture;
    using Newtonsoft.Json;
    using System.Web.Mvc;
    using System.Collections.Generic;
    using Application.ViewModel.Cadastro.Componentes.Telefone;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Sessao;

    [AllowAnonymous]
    public class TelefoneController : BaseController
    {
        public ActionResult Adicionar(Telefone telefone)
        {
            var viewModel = new TelefoneViewModel();
            var business = new TelefoneBusiness();

            try
            {
                business.Entidade = telefone;
                var telefones = TelefoneSessao.Sessao.Telefones;
                business.InserirTelefone(ref telefones);
                viewModel.Telefones = telefones;
                TelefoneSessao.Sessao.Telefones = telefones;

                if (business.EhValido)
                {
                    EmiteMensagem(business.ObterMensagens(), true);
                    return PartialView("~/Views/Cadastro/Componentes/Telefone/_GridTelefone.cshtml", viewModel);
                }
            }
            catch (JsonSerializationException ex)
            {
                AdicionarMensagem("Não foi possivel adicionar o telefone!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            return AlertErro(business.ObterMensagens());
        }

        public ActionResult Remover(string tipoTelefone, string ddd, string numero)
        {
            var viewModel = new TelefoneViewModel();
            var business = new TelefoneBusiness();
            try
            {
                var telefones = TelefoneSessao.Sessao.Telefones;
                business.RemoverTelefone(ref telefones, (ETipoTelefone)tipoTelefone.StrToInt32(), ddd, numero);
                viewModel.Telefones = telefones;
                TelefoneSessao.Sessao.Telefones = telefones;
            }
            catch (JsonSerializationException ex)
            {
                AdicionarMensagem("Não foi possivel remover o telefone!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            EmiteMensagem(business.ObterMensagens(), true);

            return PartialView("~/Views/Cadastro/Componentes/Telefone/_GridTelefone.cshtml", viewModel);
        }

        public ActionResult RemoverTodosTelefones()
        {
            var viewModel = new TelefoneViewModel();
            var business = new TelefoneBusiness();
            try
            {                
                viewModel.Telefones = new List<Telefone>();
                TelefoneSessao.Sessao.Telefones = viewModel.Telefones;
            }
            catch (JsonSerializationException ex)
            {
                AdicionarMensagem("Não foi possivel remover o telefone!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            EmiteMensagem(business.ObterMensagens(), true);

            return PartialView("~/Views/Cadastro/Componentes/Telefone/_GridTelefone.cshtml", viewModel);
        }
    }
}