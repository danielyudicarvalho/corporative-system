namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using Application.ViewModel.DividaAtiva.Administrativa.Manutencao;
    using Application.ViewModel.DividaAtiva.TermoConfissao.Novo;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using System;
    public partial class DividaAtivaTermoConfissaoController
    {
        [PermissaoAcesso("Incluir", controller)]
        public ActionResult Gerar()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var idsProcessos = TempData["listaDeProcessoDividaTermoConfissao"] as List<int>;
            return View("~/Views/DividaAtiva/TermoConfissao/Novo/InformarParcelas/InformarParcelas.cshtml", ConfigurarViewModel(new DividaAtivaTermoConfissaoNovoViewModel { IdsProcessos = idsProcessos }));
        }

        [HttpPost, PermissaoAcesso("Incluir", controller)]
        public ActionResult Gerar(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = dividaAtivaTermoConfissaoApp.Gerar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar",new {id = viewModel.TermoID});

            return View("~/Views/DividaAtiva/TermoConfissao/Novo/InformarParcelas/InformarParcelas.cshtml", ConfigurarViewModel(viewModel));
        }

        [PermissaoAcesso("Incluir", controller)]
        public PartialViewResult CalcularParcelamentoConfissaoDivida(List<int> dividasIDs, int quantidade, DateTime dataVencimento)
        {
            var viewModel = dividaAtivaTermoConfissaoApp.CalcularParcelamentoConfissaoDivida(dividasIDs, quantidade, dataVencimento, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/DividaAtiva/TermoConfissao/Novo/InformarParcelas/_Parcelas.cshtml", viewModel);
        }

        [PermissaoAcesso("Incluir", controller)]
        public ActionResult CarregarParcelasNossoNumero(string nossoNumero)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new DividaAtivaTermoConfissaoNovoViewModel { ParcelasNossoNumero = boletoApp.ObterParcelasPorNossoNumero(nossoNumero) };
            return PartialView("~/Views/DividaAtiva/TermoConfissao/Novo/InformarParcelas/_ParcelasNossoNumero.cshtml", viewModel);
        }

        [PermissaoAcesso("Incluir", controller)]
        public ActionResult CarregarParcelasSistemaLegado(int quantidade)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new DividaAtivaTermoConfissaoNovoViewModel();
            for (var numeroParcela = 1; numeroParcela <= quantidade; numeroParcela++)
            {
                viewModel.ParcelasSistemaLegado.Add(new DividaAtivaTermoConfissaoParcelaNovoViewModel { NumeroParcela = numeroParcela });
            }

            return PartialView("~/Views/DividaAtiva/TermoConfissao/Novo/InformarParcelas/_ParcelasSistemaLegado.cshtml", viewModel);
        }

        [PermissaoAcesso("Incluir", controller)]
        public ActionResult CarregarViewParcelamento(List<int> dividasIDs, bool parcelamentoJaRealizado, bool parcelamentoRealizadoNoSistemaLegado)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = ConfigurarViewModel(new DividaAtivaTermoConfissaoNovoViewModel { IdsProcessos = dividasIDs });
            return !parcelamentoJaRealizado ?
                PartialView("~/Views/DividaAtiva/TermoConfissao/Novo/InformarParcelas/_ParcelamentoNaoRealizado.cshtml", viewModel) :
                PartialView($"~/Views/DividaAtiva/TermoConfissao/Novo/InformarParcelas/{(parcelamentoRealizadoNoSistemaLegado ? "_ParcelamentoJaRealizadoSistemaLegado" : "_ParcelamentoJaRealizadoEcrea")}.cshtml", viewModel);
        }

        [PermissaoAcesso("Incluir", controller)]
        public JsonResult ObterDadosDaParcelaPeloNossoNumero(string nossoNumero)
        {
            var boletoECrea = boletoApp.ObterPorNossoNumero(nossoNumero);
            if (boletoECrea != null) return Json(new { EhValido = true, Vencimento = boletoECrea.DataVencimento.ToShortDateString(), Valor = boletoECrea.Valor.ToString("C"), DataPagamento = boletoECrea.DataPagamento.DateToStr(), ValorPago = boletoECrea.ValorPago.HasValue ? boletoECrea.ValorPago.Value.ToString("C") : string.Empty }, JsonRequestBehavior.AllowGet);

            var boletoSistemaLegado = boletoSistemaLegadoApp.ObterPorNossoNumero(nossoNumero);
            return boletoSistemaLegado != null ?
                Json(new { EhValido = true, Vencimento = boletoSistemaLegado.Vencimento.DateToStr(), Valor = boletoSistemaLegado.Valor.ToString("C"), DataPagamento = boletoSistemaLegado.DataPagamento.DateToStr(), ValorPago = boletoSistemaLegado.ValorPago.HasValue ? boletoSistemaLegado.ValorPago.Value.ToString("C") : string.Empty }, JsonRequestBehavior.AllowGet) :
                Json(new { EhValido = false, Mensagem = $"O boleto com o nosso número {nossoNumero} não foi localizado no sistema e-Crea/Legado!" }, JsonRequestBehavior.AllowGet);
        }

        private DividaAtivaTermoConfissaoNovoViewModel ConfigurarViewModel(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            viewModel.IdsProcessos = viewModel.IdsProcessos ?? new List<int>();
            viewModel.ParcelasSistemaLegado = viewModel.ParcelasSistemaLegado ?? new List<DividaAtivaTermoConfissaoParcelaNovoViewModel>();

            if (viewModel.IdsProcessos.Any(x => x != 0))
            {
                var dividas = dividaAtivaTermoConfissaoApp.ObterProcessosPorID(viewModel.IdsProcessos);
                if (dividas.Any(d => d.FaseValorID == EFaseDividaAtiva.Executiva))
                {
                    var dividasExecutivas = new List<ResultadoConsultaDividaAtivaAdministrativaViewModel>();
                    foreach (var dividaAtiva in dividas.GroupBy(d => d.DividaAtivaCobrancaExecucaoFiscalID))
                    {
                        dividasExecutivas.AddRange(dividaAtivaTermoConfissaoApp.ObterProcessosPorDividaAtivaCobrancaExecucaoFiscalID(dividaAtiva.Key ?? 0));
                    }

                    dividas = dividasExecutivas;
                }

                viewModel.Processos.AddRange(dividas);
                viewModel.ConfigurarDropDeParcelas(dividaAtivaTermoConfissaoApp.ObterQuantidadeMaximaDeParcelas(viewModel.IdsProcessos));
                viewModel.BoletosHonorarioSucumbencia = boletoApp.ObterManuaisPorTipoCriterioPagadorPessoaID(new[] { ETipoCriterioCobranca.Honorários_de_Sucumbência_PF, ETipoCriterioCobranca.Honorários_de_Sucumbência_PJ }, viewModel.Processos.FirstOrDefault()?.PessoaInteressadoID ?? 0);
            }

            foreach (var parcela in viewModel.ParcelasSistemaLegado.Where(p => !string.IsNullOrWhiteSpace(p.NossoNumeroParcela)))
            {
                var boletoECrea = boletoApp.ObterPorNossoNumero(parcela.NossoNumeroParcela);
                if (boletoECrea != null)
                {
                    parcela.ValorPago = boletoECrea.ValorPago.HasValue ? boletoECrea.ValorPago.Value.ToString("C") : string.Empty;
                    parcela.DataPagamento = boletoECrea.DataPagamento.DateToStr();
                    parcela.ValorParcela = boletoECrea.Valor.ToString("C");
                    parcela.DataVencimentoParcela = boletoECrea.DataVencimento.ToShortDateString();
                    continue;
                }

                var boletoSistemaLegado = boletoSistemaLegadoApp.ObterPorNossoNumero(parcela.NossoNumeroParcela);
                if (boletoSistemaLegado == null) continue;

                parcela.ValorPago = boletoSistemaLegado.ValorPago.HasValue ? boletoSistemaLegado.ValorPago.Value.ToString("C") : string.Empty;
                parcela.DataPagamento = boletoSistemaLegado.DataPagamento.DateToStr();
                parcela.ValorParcela = boletoSistemaLegado.Valor.ToString("C");
                parcela.DataVencimentoParcela = boletoSistemaLegado.Vencimento.DateToStr();
            }

            if (!string.IsNullOrWhiteSpace(viewModel.NossoNumero))
                viewModel.ParcelasNossoNumero = boletoApp.ObterParcelasPorNossoNumero(viewModel.NossoNumero);

            return viewModel;
        }
    }
}