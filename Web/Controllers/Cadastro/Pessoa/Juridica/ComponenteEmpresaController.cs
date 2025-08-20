namespace MVC.Controllers.Cadastro.Pessoa.Juridica
{
    using Application.ViewModel.Cadastro.Pessoa;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    [AllowAnonymous]
    public class ComponenteEmpresaController : BaseController
    {
        private ComponenteEmpresaBusiness _business;
        private ComponenteEmpresaBusiness business => _business ?? (_business = new ComponenteEmpresaBusiness());
        private PessoaJuridicaBusiness _pessoaJuridicaBusiness;
        private PessoaJuridicaBusiness pessoaJuridicaBusiness => _pessoaJuridicaBusiness ?? (_pessoaJuridicaBusiness = new PessoaJuridicaBusiness());

        public ActionResult Novo(int id, int naturezaid)
        {
            var pj = new PessoaJuridicaBusiness().Obter(id);
            var viewModel = new ComponenteEmpresaViewModel
            {
                PessoaJuridicaID = id,
                Qualificacoes = new NaturezaJuridicaBusiness().ObterQualificacaoPorNaturezaJuridica(naturezaid).ToList(),
                TipoEmpresaValorID = pj?.TipoEmpresaValorID ?? 0
            };

            return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/_ComponentesModal.cshtml", viewModel);
        }

        public ActionResult Editar(int id, int naturezaid)
        {
            var obj = business.Obter(id);
            var viewModel = Mapper.Map<ComponenteEmpresaViewModel>(obj);
            var naturezaJuridicaBusiness = new NaturezaJuridicaBusiness();
            viewModel.Qualificacoes = naturezaJuridicaBusiness.ObterQualificacaoPorNaturezaJuridica(naturezaid).ToList();
            if (obj.ProfissionalSistemaID.HasValue) viewModel.Profissionais = new List<ProfissionalSistema> { obj.ProfissionalSistema };
            if (obj.EmpresaSistemaID.HasValue) viewModel.Empresas = new List<EmpresaSistema> { obj.EmpresaSistema };

            return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/_ComponentesModal.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult Inserir(ComponenteEmpresaViewModel viewModel)
        {
            pessoaJuridicaBusiness.AdicionarOuEditarComponente(Mapper.Map<ComponenteEmpresa>(viewModel), UsuarioEstaLogado ? UsuarioLogado.UsuarioID : (int?)null);
            if (!pessoaJuridicaBusiness.EhValido) return AlertErro(pessoaJuridicaBusiness.ObterMensagens());

            EmiteMensagem(pessoaJuridicaBusiness.ObterMensagens(), true);
            viewModel.Componentes = business.ObterComponentesAtivos(viewModel.PessoaJuridicaID);
            return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/_ComponenteEmpresaResultado.cshtml", viewModel);
        }

        public PartialViewResult Cancelar(int id, int pessoaID)
        {
            pessoaJuridicaBusiness.CancelarComponente(pessoaID, id, UsuarioEstaLogado ? UsuarioLogado.UsuarioID : (int?)null);
            EmiteMensagem(pessoaJuridicaBusiness.ObterMensagens(), true);
            return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/_ComponenteEmpresaResultado.cshtml", new ComponenteEmpresaViewModel { Componentes = business.ObterComponentesAtivos(pessoaID) });
        }
    }
}