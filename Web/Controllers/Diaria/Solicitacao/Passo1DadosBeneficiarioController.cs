namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Cadastro.Pessoa;
    using Application.ViewModel.Diaria.Solicitacao.Passo;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.PF;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Corrigir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.ObterParaCorrecao(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return !viewModel.EhValido ? RedirecionarParaIndex() : RedirectToAction("Passo1", new { id = viewModel.DiariaSolicitacaoID });
        }

        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo1(int? id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!id.HasValue) return View("~/Views/Diaria/Solicitacao/Passo/DadosBeneficiario.cshtml", new Passo1DadosBeneficiarioViewModel());

            var viewModel = _diariaSolicitacaoApp.ObterParaAlterarDadosBeneficiario(id.Value);
            if (!viewModel.EhValido) return RedirecionarParaIndex();

            return View("~/Views/Diaria/Solicitacao/Passo/DadosBeneficiario.cshtml", ConfigurarViewModelPasso1(_diariaSolicitacaoApp.Entidade?.PessoaFisica, viewModel));
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo1(Passo1DadosBeneficiarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.InformarDadosBeneficiario(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction(viewModel.ObterProximoPasso(), new { id = viewModel.DiariaSolicitacaoID });

            return View("~/Views/Diaria/Solicitacao/Passo/DadosBeneficiario.cshtml", ConfigurarViewModelPasso1(_diariaSolicitacaoApp.Entidade?.PessoaFisica, viewModel));
        }

        [PermissaoAcesso("Inserir", Controller)]
        public JsonResult ObterBeneficiariosSelect2Query(Select2Query param)
        {
            return Json(_pessoaFisicaApp.ObterPorCpfOuNomeSelect2(param, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }

        private Passo1DadosBeneficiarioViewModel ConfigurarViewModelPasso1(PessoaFisica pessoaFisica, Passo1DadosBeneficiarioViewModel viewModel)
        {
            if (viewModel.PessoaFisicaID.HasValue)
                viewModel.Beneficiarios = new List<PessoaFisicaViewModel> { _pessoaFisicaApp.ObterPorID(viewModel.PessoaFisicaID.Value) };

            var tipoBeneficiarioDoCargo = (pessoaFisica?.ColaboradoresAtivos.Any() ?? false) ? pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional?.Cargo?.TipoBeneficiarioDiariaValorID ?? 0 : ETipoBeneficiario.Convidado;
            if (tipoBeneficiarioDoCargo != ETipoBeneficiario.Convidado)
            {
                viewModel.TiposBeneficiario = new List<SelectListItem>
                {
                    new SelectListItem { Text = ETipoBeneficiario.Convidado.Descricao(), Value = ((int)ETipoBeneficiario.Convidado).ToString() },
                    new SelectListItem { Text = tipoBeneficiarioDoCargo.Descricao(), Value = ((int)tipoBeneficiarioDoCargo).ToString() }
                };
            }

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}