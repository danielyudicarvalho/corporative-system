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
    using System.Linq;
    using System.Web.Mvc;

    public partial class CurriculoProfissionalController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarModalIdioma()
        {
            var idiomas = idiomaBusiness.ObterAtivos();
            var viewModel = new IdiomaCurriculoViewModel { Idiomas = idiomas.Select(x => new SelectListItem { Value = x.IdiomaID.ToString(), Text = x.Nome }).ToList() };
            return PartialView("~/Views/Cadastro/Curriculo/Inserir/Idioma/_ModalIdiomaCurriculo.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarIdioma(string grid, string idioma)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new CurriculoViewModel();
            try
            {
                var o = JObject.Parse(grid);
                var lista = JsonConvert.DeserializeObject<List<IdiomaCurriculo>>(o["Idiomas"].ToString());
                var idiomaViewModel = JsonConvert.DeserializeObject<IdiomaCurriculoViewModel>(idioma);
                var idiomaModal = new IdiomaCurriculo();

                if (idiomaViewModel.IdiomaID.HasValue)
                    idiomaModal.IdiomaID = idiomaViewModel.IdiomaID.Value;

                if (idiomaViewModel.NivelValorID.HasValue)
                    idiomaModal.NivelValorID = idiomaViewModel.NivelValorID.Value;

                viewModel.IdiomasCurriculo = idiomaCurriculoBusiness.AdicionarIdioma(lista, idiomaModal);

                if (!idiomaCurriculoBusiness.EhValido) return AlertErro(idiomaCurriculoBusiness.ObterMensagens());

                carregaInformacoesIdioma(ref viewModel);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return AlertErro(new List<Mensagem>() { new Mensagem("Erro ao adicionar o idioma!", ETipoMensagem.ERRO) });
            }

            return PartialView("~/Views/Cadastro/Curriculo/Inserir/Idioma/_Idiomas.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverIdioma(string grid, string indice)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new CurriculoViewModel();
            var o = JObject.Parse(grid);
            var lista = JsonConvert.DeserializeObject<List<IdiomaCurriculo>>(o["Idiomas"].ToString());
            viewModel.IdiomasCurriculo = idiomaCurriculoBusiness.RemoverIdioma(lista, indice.StrToInt32());

            if (!idiomaCurriculoBusiness.EhValido) return AlertErro(idiomaCurriculoBusiness.ObterMensagens());

            return PartialView("~/Views/Cadastro/Curriculo/Inserir/Idioma/_Idiomas.cshtml", viewModel);
        }

        private void carregaInformacoesIdioma(ref CurriculoViewModel viewModel)
        {
            foreach (var item in viewModel.IdiomasCurriculo)
            {
                if (item.Idioma == null || string.IsNullOrEmpty(item.Idioma.Nome))
                    item.Idioma = idiomaBusiness.Obter(item.IdiomaID);
            }
        }
    }
}