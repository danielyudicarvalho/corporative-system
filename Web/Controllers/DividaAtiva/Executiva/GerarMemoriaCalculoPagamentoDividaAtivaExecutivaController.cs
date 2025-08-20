namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.DividaAtiva.Executiva.MemoriaCalculoPagamento;
    using Architecture;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DividaAtivaExecutivaController
    {
        [PermissaoAcesso("GerarMemoriaCalculoPagamento", controller)]
        public ActionResult GerarMemoriaCalculoPagamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Descontos = null;
            var viewModel = _cobrancaExecucaoFiscalApp.ObterParaGerarMemoriaCalculoPagamento(id, UsuarioLogado);
            if (viewModel.EhValido)
            {
                Descontos = viewModel.Descontos;
                return View("~/Views/DividaAtiva/Executiva/MemoriaCalculoPagamento/Gerar.cshtml", ConfigurarViewModelGerarMemoriaCalculo(viewModel));
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("GerarMemoriaCalculoPagamento", controller), ValidateInput(false)]
        public ActionResult GerarMemoriaCalculoPagamento(GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Descontos = Descontos;
            viewModel = _cobrancaExecucaoFiscalApp.GerarMemoriaCalculoPagamento(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/DividaAtiva/Executiva/MemoriaCalculoPagamento/Gerar.cshtml", ConfigurarViewModelGerarMemoriaCalculo(viewModel));

            Descontos = null;
            return RedirectToAction("Visualizar", new { id = viewModel.DividaAtivaCobrancaExecucaoFiscalID });
        }

        [PermissaoAcesso("GerarMemoriaCalculoPagamento", controller)]
        public JsonResult ObterMotivosDescontoGerarMemoriaCalculoPagamento()
        {
            return Json(_processoMotivoApp.ObterAtivosPorAcaoDividaAtivaExecucaoFiscal(EAcaoDividaAtivaCobrancaExecucaoFiscal.Memória_de_cálculo_para_pagamento_gerada).Select(x => new Select2(x.ProcessoMotivoID, x.Descricao)), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("GerarMemoriaCalculoPagamento", controller)]
        public ActionResult AdicionarDescontoGerarMemoriaCalculoPagamento(DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel viewModelDesconto)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel { Descontos = Descontos };
            viewModelDesconto.DescricaoMotivo = _processoMotivoApp.ObterPorID(viewModelDesconto.ProcessoMotivoID ?? 0)?.Descricao;
            viewModel.AdicionarDesconto(viewModelDesconto);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Executiva/MemoriaCalculoPagamento/_Descontos.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarMemoriaCalculoPagamento", controller)]
        public ActionResult RemoverDescontoGerarMemoriaCalculoPagamento(Guid codigo)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel { Descontos = Descontos };
            viewModel.RemoverDesconto(codigo);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Executiva/MemoriaCalculoPagamento/_Descontos.cshtml", viewModel);
        }

        private GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel ConfigurarViewModelGerarMemoriaCalculo(GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel viewModel)
        {
            viewModel.Percentuais = _criterioCobrancaApp.ObterSelectListItemPorIntervaloDeFaixa(ETipoCriterioCobranca.Honorários_de_Sucumbência_PF);
            return viewModel;
        }
        private List<DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel> Descontos
        {
            get
            {
                var lista = Session["DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel"] as List<DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel>;
                if (lista == null)
                {
                    lista = new List<DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel>();
                    Session["DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel"] = lista;
                }

                return lista;
            }
            set { Session["DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel"] = value; }
        }
    }
}