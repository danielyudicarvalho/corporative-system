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
        public ActionResult CarregarModalCurso()
        {
            return PartialView("~/Views/Cadastro/Curriculo/Inserir/Curso/_ModalCursoCurriculo.cshtml", new CursoCurriculoViewModel());
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarCurso(string grid, string curso)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new CurriculoViewModel();

            try
            {
                var o = JObject.Parse(grid);
                var lista = JsonConvert.DeserializeObject<List<CursoCurriculo>>(o["Cursos"].ToString());
                var cursoModal = JsonConvert.DeserializeObject<CursoCurriculo>(curso);
                viewModel.CursosCurriculo = cursoCurriculoBusiness.AdicionarCurso(lista, cursoModal);

                if (!cursoCurriculoBusiness.EhValido) return AlertErro(cursoCurriculoBusiness.ObterMensagens());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return AlertErro(new List<Mensagem>() { new Mensagem("Erro ao adicionar o Curso!", ETipoMensagem.ERRO) });
            }

            return PartialView("~/Views/Cadastro/Curriculo/Inserir/Curso/_Cursos.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverCurso(string grid, string indice)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new CurriculoViewModel();
            var o = JObject.Parse(grid);
            var lista = JsonConvert.DeserializeObject<List<CursoCurriculo>>(o["Cursos"].ToString());
            viewModel.CursosCurriculo = cursoCurriculoBusiness.RemoverCurso(lista, indice.StrToInt32());

            if (!cursoCurriculoBusiness.EhValido) return AlertErro(cursoCurriculoBusiness.ObterMensagens());

            return PartialView("~/Views/Cadastro/Curriculo/Inserir/Curso/_Cursos.cshtml", viewModel);
        }
    }
}