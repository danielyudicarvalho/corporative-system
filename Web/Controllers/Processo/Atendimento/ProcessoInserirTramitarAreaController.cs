namespace MVC.Controllers.Processo.Atendimento
{
    using Application.ViewModel.DepartamentoAssessoriaTecnica.Processo;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.DepartamentoAssessoriaTecnica.Processo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Linq;
    using System.Web.Mvc;

    public class ProcessoInserirTramitarAreaController : BaseController
    {
        private const string controller = "ProcessoInserirTramitarArea";

        private ProcessoInserirTramitarAreaBusiness _processoInserirTramitarAreaBusiness;
        private ProcessoInserirTramitarAreaBusiness processoInserirTramitarAreaBusiness => _processoInserirTramitarAreaBusiness ?? (_processoInserirTramitarAreaBusiness = new ProcessoInserirTramitarAreaBusiness());

        private PessoaAreaBusiness _pessoaAreaBusiness;
        private PessoaAreaBusiness pessoaAreaBusiness => _pessoaAreaBusiness ?? (_pessoaAreaBusiness = new PessoaAreaBusiness());

        private AreaBusiness _areaBusiness;
        private AreaBusiness areaBusiness => _areaBusiness ?? (_areaBusiness = new AreaBusiness());

        public JsonResult ObterRelatoresAtivos(int areaID)
        {
            var retorno = pessoaAreaBusiness.ObterRelatoresAtivos(areaID).OrderBy(x => x.Pessoa.Nome).AsEnumerable().Select(x => new SelectListItem
            {
                Text = $"{x.Pessoa.Nome} ({x.Cargo.Nome})",
                Value = x.PessoaAreaID.ToString()
            }).ToList();

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InserirArea", controller)]
        public ActionResult InserirArea(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!processoInserirTramitarAreaBusiness.PodeInserirArea(id))
            {
                EmiteMensagem(processoInserirTramitarAreaBusiness.ObterMensagens());
                return RedirectToAction("Index", "Processo");
            }

            var vm = new ProcessoInserirTramitarAreaViewModel { ProcessoID = id };
            PreencherViewModelInserirArea(vm);
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/InserirTramitarArea/Inserir.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("InserirArea", controller)]
        public ActionResult InserirArea(ProcessoInserirTramitarAreaViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            processoInserirTramitarAreaBusiness.UsuarioLogado = UsuarioLogado;
            processoInserirTramitarAreaBusiness.ProcessoInserirTramitarArea = Mapper.Map<ProcessoInserirTramitarArea>(vm);
            processoInserirTramitarAreaBusiness.InserirAreaRelato();
            EmiteMensagem(processoInserirTramitarAreaBusiness.ObterMensagens());

            if (processoInserirTramitarAreaBusiness.EhValido) return RedirectToAction("Index", "Processo");

            PreencherViewModelInserirArea(vm);
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/InserirTramitarArea/Inserir.cshtml", vm);
        }

        [PermissaoAcesso("TramitarArea", controller)]
        public ActionResult TramitarArea(int id, int areaResponsavelProcessoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!processoInserirTramitarAreaBusiness.PodeTramitarArea(id, areaResponsavelProcessoID))
            {
                EmiteMensagem(processoInserirTramitarAreaBusiness.ObterMensagens());
                return RedirectToAction("Index", "Processo");
            }

            var vm = new ProcessoInserirTramitarAreaViewModel { ProcessoID = id };
            PreencherViewModelInserirArea(vm);
            vm.AreaResponsavelProcessoIDOrigem = areaResponsavelProcessoID;
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/InserirTramitarArea/Tramitar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("TramitarArea", controller)]
        public ActionResult TramitarArea(ProcessoInserirTramitarAreaViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            processoInserirTramitarAreaBusiness.UsuarioLogado = UsuarioLogado;
            processoInserirTramitarAreaBusiness.ProcessoInserirTramitarArea = Mapper.Map<ProcessoInserirTramitarArea>(vm);
            processoInserirTramitarAreaBusiness.TramitarAreaRelato();
            EmiteMensagem(processoInserirTramitarAreaBusiness.ObterMensagens());

            if (processoInserirTramitarAreaBusiness.EhValido) return RedirectToAction("Index", "Processo");

            PreencherViewModelInserirArea(vm);
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/InserirTramitarArea/Tramitar.cshtml", vm);
        }

        private void PreencherViewModelInserirArea(ProcessoInserirTramitarAreaViewModel vm)
        {
            vm.Processo = processoInserirTramitarAreaBusiness.Obter(vm.ProcessoID);
            vm.Instancias = areaBusiness.ObterCamarasAtivas();

            if (vm.Processo.AreasResponsaveisAtivas.Any(ar => ar.TituloProfissionalID.HasValue))
            {
                vm.Titulos = vm.Processo.AreasResponsaveisAtivas.AsEnumerable().Select(ar => new
                {
                    TituloProfissionalID = ar.TituloProfissionalID.ToString(),
                    Descricao = ar.TituloProfissional.ObterDescricaoTitulo((vm.Processo.Solicitacao.Pessoa as PessoaFisica)?.TipoSexoID)
                }).Distinct().Select(ar => new SelectListItem
                {
                    Value = ar.TituloProfissionalID,
                    Text = ar.Descricao
                }).ToList();
            }

            vm.PrecisaInformarRelator = vm.Processo.SituacaoValorID == ESituacaoProcessoAtendimento.DISTRIBUÍDO;
            if (vm.AreaID.HasValue && vm.AreaID.Value != 0)
            {
                vm.Relatores = pessoaAreaBusiness.ObterRelatoresAtivos(vm.AreaID.Value).OrderBy(x => x.Pessoa.Nome).AsEnumerable().Select(x => new SelectListItem
                {
                    Text = $"{x.Pessoa.Nome} ({x.Cargo.Nome})",
                    Value = x.PessoaAreaID.ToString()
                }).ToList();
            }
        }
    }
}