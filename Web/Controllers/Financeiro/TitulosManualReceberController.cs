namespace MVC.Controllers.Financeiro
{
    using Application.ViewModel.Financeiro.TitulosReceber;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class TitulosReceberController 
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ObterTiposCriterios(int pessoaID)
        {
            var tipo = pessoaSimplificadaApp.ObterTipoPessoa(pessoaID);

            if (HttpContext.Request.IsAjaxRequest() && tipo != 0)
            {   
                    var tipos = tipoCriterioCobrancaApp.ObterTiposCriteriosPorTipoPessoa(tipo); 
                    return Json(tipos, JsonRequestBehavior.AllowGet);               
            }

            return Json(new SelectList(new List<TipoCriterioCobranca>(), "TipoCriterioCobrancaID", "Descricao"), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarPreVisualizacao(TituloManualViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _tituloFinanceiroApp.MontarTituloManual(viewModel, UsuarioLogado);
            
            EmiteMensagem(viewModel.ObterMensagens());            

            return PartialView("~/Views/Financeiro/TitulosReceber/Inserir/_PreVisualizacao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarValorEInformacoes(int tipoCriterioCobrancaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new TituloManualViewModel();
            var criterioCobrancaViewModel = criterioCobrancaApp.ObterCriterioCobrancaDoExercicioPorPorTipoCriterioID(tipoCriterioCobrancaID);
            viewModel.ConfigurarCriterio(criterioCobrancaViewModel);  
            viewModel.DataVencimentoSugestao = feriadoApplication.ObterDiaUtilMaisProximo(DateTime.Now.Date.AddDays(criterioCobrancaViewModel.QuantidadeDiasAVencer));
            if (criterioCobrancaViewModel.Faixas.Any())
            {
                viewModel.Faixas = criterioCobrancaViewModel.Faixas.Select(f => new SelectListItem { Text = f.IntervaloFaixaStr(), Value = f.FaixaCriterioCobrancaID.ToString() }).ToList();
            }
            return PartialView("~/Views/Financeiro/TitulosReceber/Inserir/_InserirValorEInformacoes.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult Select2QueryPagador(Select2Query query)
        {
            var pessoas = pessoaApplication.ObterPessoasPorNomeCpfCnpjSelect2(query);            

            return Json(pessoas, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            var viewModel = new TituloManualViewModel();
            return View("~/Views/Financeiro/TitulosReceber/Inserir/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(TituloManualViewModel viewModel)
        {
            viewModel = _tituloFinanceiroApp.Inserir(viewModel, UsuarioLogado);
            
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            if (viewModel.PagadorPessoaID == 0) return View("~/Views/Financeiro/TitulosReceber/Inserir/Inserir.cshtml", viewModel);

            var pessoa = pessoaApplication.ObterPorID(viewModel.PagadorPessoaID);
            viewModel.Pagadores = new List<SelectListItem>() { new SelectListItem { Text = $"{pessoa.CpfCnpj.FormatarIeCpfCnpj()} - {pessoa.Nome}", Value = pessoa.PessoaID.ToString() } };

            viewModel.TiposCriterioCobranca = tipoCriterioCobrancaApp.ObterTiposCriteriosPorTipoPessoa(pessoaSimplificadaApp.ObterTipoPessoa(viewModel.PagadorPessoaID));

            if (viewModel.TipoCriterioCobrancaID == 0) return View("~/Views/Financeiro/TitulosReceber/Inserir/Inserir.cshtml", viewModel);

            var c = criterioCobrancaApp.ObterCriterioCobrancaDoExercicioPorPorTipoCriterioID(viewModel.TipoCriterioCobrancaID);
            viewModel.ValorMutavel = c.ValorMutavel;

            if (!c.ValorMutavel) viewModel.Valor = c.Valor ?? 0;

            viewModel.QuantidadeMaximaParcelasDoCriterio = c.QuantidadeMaximaParcelamento;
            viewModel.DataVencimentoSugestao = feriadoApplication.ObterDiaUtilMaisProximo(DateTime.Now.Date.AddDays(c.QuantidadeDiasAVencer));
            return View("~/Views/Financeiro/TitulosReceber/Inserir/Inserir.cshtml", viewModel);
        }

    }
}