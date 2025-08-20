namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional.Curriculo
{
    using Application.ViewModel.Cadastro.Curriculo.Inserir;
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.Curriculo;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public partial class CurriculoProfissionalController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarModalUrl()
        {
            return PartialView("~/Views/Cadastro/Curriculo/Inserir/URL/_ModalUrlCurriculo.cshtml", new UrlCurriculoViewModel());
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarUrl(string grid, string url)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new CurriculoViewModel();

            try
            {
                var o = JObject.Parse(grid);
                var lista = JsonConvert.DeserializeObject<List<UrlCurriculo>>(o["URLs"].ToString());

                viewModel.UrlsCurriculo = urlCurriculoBusiness.AdicionarUrl(lista, new UrlCurriculo() { Url = url });

                if (!urlCurriculoBusiness.EhValido)
                    return AlertErro(urlCurriculoBusiness.ObterMensagens());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return AlertErro(new List<Mensagem>() { new Mensagem("Erro ao adicionar a URL!", ETipoMensagem.ERRO) });
            }

            return PartialView("~/Views/Cadastro/Curriculo/Inserir/URL/_Urls.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverUrl(string grid, string indice)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new CurriculoViewModel();
            var o = JObject.Parse(grid);
            var lista = JsonConvert.DeserializeObject<List<UrlCurriculo>>(o["URLs"].ToString());
            viewModel.UrlsCurriculo = urlCurriculoBusiness.Remover(lista, indice.StrToInt32());

            if (!urlCurriculoBusiness.EhValido)
                return AlertErro(urlCurriculoBusiness.ObterMensagens());

            return PartialView("~/Views/Cadastro/Curriculo/Inserir/URL/_Urls.cshtml", viewModel);
        }
    }
}