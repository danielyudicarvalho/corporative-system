namespace MVC.Controllers.Cadastro.Instituicao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using AutoMapper;
    using System.Linq;
    using System.Web.Mvc;
    using System.Collections.Generic;
    using Domain.Logic.Entities;
    using Business.Logic.Cadastro;
    using Application.ViewModel.Cadastro.Curso;

    public partial class InstituicaoCampusController
    {
        private CursoBusiness _cursoBusiness;
        private CursoBusiness cursoBusiness => _cursoBusiness ?? (_cursoBusiness = new CursoBusiness());

        [PermissaoAcesso("Index", controller)]
        public ActionResult PesquisarModalCurso(PesquisaCursoViewModel vm)
        {
            cursoBusiness.PaginaAtual = vm.PaginaAtual;
            cursoBusiness.Entidade = Mapper.Map<Curso>(vm);
            cursoBusiness.ConsultarPaginacao();
            vm.QtdItens = cursoBusiness.QtdtItens;
            vm.QtdPaginas = cursoBusiness.QtdPaginas;
            if (vm.QtdItens > 0)
                vm.Cursos = cursoBusiness.Cursos.AsEnumerable().Select(Mapper.Map<CursoViewModel>).ToList();

            return PartialView("~/Views/Cadastro/InstituicaoCampus/Curso/_ResultadoPesquisaCurso.cshtml", vm);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult AdicionarCurso(CursoViewModel vm)
        {
            if (Cursos.Any(c => c.CursoID == vm.CursoID))
                return AlertErro(new List<Mensagem> { new Mensagem("Curso já adicionado!", ETipoMensagem.INFORMATIVO) });

            Cursos.Add(vm);
            AdicionarMensagem($"Curso <strong>{vm.Nome}</strong> foi adicionado com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return PartialView("~/Views/Cadastro/InstituicaoCampus/Curso/_Cursos.cshtml", Cursos);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult RemoverCurso(CursoViewModel vm)
        {
            if (Cursos.All(c => c.CursoID != vm.CursoID))
                return AlertErro(new List<Mensagem> { new Mensagem("Curso não encontrado!", ETipoMensagem.INFORMATIVO) });

            Cursos.Remove(Cursos.FirstOrDefault(c => c.CursoID == vm.CursoID));
            AdicionarMensagem($"Curso <strong>{vm.Nome}</strong> foi removido com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return PartialView("~/Views/Cadastro/InstituicaoCampus/Curso/_Cursos.cshtml", Cursos);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult Select2QueryCursos(Select2Query param)
        {
            return Json(cursoBusiness.Select2QueryCurso(param), JsonRequestBehavior.AllowGet);
        }

        private List<CursoViewModel> Cursos
        {
            get
            {
                var lista = Session["CursosInstituicao"] as List<CursoViewModel>;
                if (lista == null)
                {
                    lista = new List<CursoViewModel>();
                    Session["CursosInstituicao"] = lista;
                }

                return lista;
            }
            set { Session["CursosInstituicao"] = value; }
        }
    }
}