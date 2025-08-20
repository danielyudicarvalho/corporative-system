namespace MVC.Controllers.Cadastro.Instituicao
{
    using Application.ViewModel.Cadastro.InstituicaoCampus;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Architecture;
    using Business.Logic.Cadastro;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.ConstantTypes;
    using AutoMapper;
    using System.Linq;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes.Cadastro;

    public partial class InstituicaoCampusController : BaseController
    {
        private const string controller = "InstituicaoCampus";

        private InstituicaoCampusBusiness _business;
        private InstituicaoCampusBusiness business => _business ?? (_business = new InstituicaoCampusBusiness());

        private PessoaJuridicaBusiness _pessoaJuridicaBusiness;
        private PessoaJuridicaBusiness pessoaJuridicaBusiness => _pessoaJuridicaBusiness ?? (_pessoaJuridicaBusiness = new PessoaJuridicaBusiness());

        private MunicipioBusiness _municipioBusiness;
        private MunicipioBusiness municipioBusiness => _municipioBusiness ?? (_municipioBusiness = new MunicipioBusiness());

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/InstituicaoCampus/Index.cshtml", new PesquisaInstituicaoCampusViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult Filtrar(PesquisaInstituicaoCampusViewModel vm)
        {
            Consulta(vm);
            return PartialView("~/Views/Cadastro/InstituicaoCampus/_Filtrar.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparDadosSessao();
            InstituicaoCampusViewModel vm = new InstituicaoCampusViewModel();
            ConfigurarViewModel(vm);

            return View("~/Views/Cadastro/InstituicaoCampus/Inserir.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(InstituicaoCampusViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = Mapper.Map<InstituicaoCampus>(vm);
            business.Entidade.CursosCampus = Cursos.Select(Mapper.Map<InstituicaoCurso>).ToList();
            business.Entidade.Enderecos = Enderecos.Select(Mapper.Map<Endereco>).ToList();
            business.Entidade.Telefones = Telefones.Select(Mapper.Map<Telefone>).ToList();
            business.UsuarioLogado = UsuarioLogado;
            business.Inserir();
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
            {
                LimparDadosSessao();
                return RedirectToAction("Index");
            }

            ConfigurarViewModel(vm);
            return View("~/Views/Cadastro/InstituicaoCampus/Inserir.cshtml", vm);
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparDadosSessao();
            InstituicaoCampus instituicaoCampus = business.Obter(id);
            if (instituicaoCampus.SituacaoValorID == ESituacao.EXCLUÍDO)
            {
                AdicionarMensagem("A Instituição não pode ser editada, porque já foi excluída!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            InstituicaoCampusViewModel vm = Mapper.Map<InstituicaoCampusViewModel>(instituicaoCampus);
            
            Cursos.AddRange(vm.Cursos);
            Enderecos.AddRange(vm.Enderecos);
            Telefones.AddRange(vm.Telefones);
            ConfigurarViewModel(vm);

            return View("~/Views/Cadastro/InstituicaoCampus/Editar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(InstituicaoCampusViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = Mapper.Map<InstituicaoCampus>(vm);
            business.Entidade.CursosCampus = Cursos.Select(Mapper.Map<InstituicaoCurso>).ToList();
            business.Entidade.Enderecos = Enderecos.Select(Mapper.Map<Endereco>).ToList();
            business.Entidade.Telefones = Telefones.Select(Mapper.Map<Telefone>).ToList();
            business.UsuarioLogado = UsuarioLogado;
            business.Editar();
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
            {
                LimparDadosSessao();
                return RedirectToAction("Index");
            }

            ConfigurarViewModel(vm);
            return View("~/Views/Cadastro/InstituicaoCampus/Editar.cshtml", vm);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/InstituicaoCampus/Visualizar.cshtml", business.Obter(id));
        }

        [PermissaoAcesso("Excluir", controller)]
        public ActionResult Excluir(int id, PesquisaInstituicaoCampusViewModel vm = null)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new InstituicaoCampus { InstituicaoCampusID = id };
            business.Excluir();
            EmiteMensagem(business.ObterMensagens());
            Consulta(vm);
            return PartialView("~/Views/Cadastro/InstituicaoCampus/_Filtrar.cshtml", vm);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterPessoaJuridica(string cnpj)
        {
            var pj = pessoaJuridicaBusiness.ObterPorCNPJ(cnpj.RemoveMascara()) ?? new PessoaJuridica();
            return Json(new { Nome = pj.Nome, Email = pj.Email }, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult Select2QueryInstituicaoCampus(Select2Query query)
        {
            return Json(business.Select2QueryInstituicaoCampus(query), JsonRequestBehavior.AllowGet);
        }

        private void LimparDadosSessao()
        {
            Cursos = null;
            Telefones = null;
            Enderecos = null;
        }
        private void Consulta(PesquisaInstituicaoCampusViewModel vm)
        {
            business.PaginaAtual = vm.PaginaAtual;
            business.Entidade = Mapper.Map<InstituicaoCampus>(vm);
            business.ConsultarPaginacao();
            vm.QtdItens = business.QtdtItens;
            vm.QtdPaginas = business.QtdPaginas;
            if (vm.QtdItens > 0)
                vm.InstituicoesCampus = business.InstituicoesCampus.AsEnumerable().Select(Mapper.Map<InstituicaoCampusViewModel>).ToList();
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
        private void ConfigurarViewModel(InstituicaoCampusViewModel vm)
        {
            vm.Cursos = Cursos;
            vm.Telefones = Telefones;
            vm.Enderecos = Enderecos;
            vm.UnidadeFederativaID = vm.UnidadeFederativaID ?? EUF.MS;
            vm.Municipios = municipioBusiness.ObterPorUF(vm.UnidadeFederativaID.Descricao()).AsEnumerable().Select(m => new SelectListItem
            {
                Text = m.Nome,
                Value = m.MunicipioID.ToString(),
                Selected = m.MunicipioID == vm.MunicipioID
            });
        }
    }
}