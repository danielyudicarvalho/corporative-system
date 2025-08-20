namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using Application.ViewModel.DividaAtiva.Administrativa.Manutencao;
    using Application.ViewModel.DividaAtiva.TermoConfissao.Novo;
    using Architecture;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using System;
    public partial class DividaAtivaTermoConfissaoController
    {
        [PermissaoAcesso("IncluirRecuperacaoCredito", controller)]
        public ActionResult GerarRecuperacaoCredito()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var idsProcessos = TempData["listaDeProcessoDividaTermoConfissao"] as List<int>;
            return View("~/Views/DividaAtiva/TermoConfissao/RecuperacaoCredito/InformarParcelas.cshtml", ConfigurarRecuperacaoCreditoViewModel(new DividaAtivaTermoConfissaoNovoViewModel { IdsProcessos = idsProcessos }));
        }

        [HttpPost, PermissaoAcesso("IncluirRecuperacaoCredito", controller)]
        public ActionResult GerarRecuperacaoCredito(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = dividaAtivaTermoConfissaoApp.GerarRecuperacaoCredito(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar",new {id = viewModel.TermoID});

            return View("~/Views/DividaAtiva/TermoConfissao/RecuperacaoCredito/InformarParcelas.cshtml", ConfigurarRecuperacaoCreditoViewModel(viewModel));
        }

        [PermissaoAcesso("IncluirRecuperacaoCredito", controller)]
        public PartialViewResult CalcularParcelamentoConfissaoDividaRecuperacaoCredito(List<int> dividasIDs, int quantidade, DateTime dataVencimento)
        {
            var viewModel = dividaAtivaTermoConfissaoApp.CalcularParcelamentoConfissaoDividaRecuperacaoCredito(dividasIDs, quantidade,dataVencimento, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/DividaAtiva/TermoConfissao/Novo/InformarParcelas/_Parcelas.cshtml", viewModel);
        }


        private DividaAtivaTermoConfissaoNovoViewModel ConfigurarRecuperacaoCreditoViewModel(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            viewModel.IdsProcessos = viewModel.IdsProcessos ?? new List<int>();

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
                viewModel.ConfigurarDropDeParcelasRecuperacaoCredito(dividaAtivaTermoConfissaoApp.ObterQuantidadeMaximaDeParcelas(viewModel.IdsProcessos));
                viewModel.BoletosHonorarioSucumbencia = boletoApp.ObterManuaisPorTipoCriterioPagadorPessoaID(new[] { ETipoCriterioCobranca.Honorários_de_Sucumbência_PF, ETipoCriterioCobranca.Honorários_de_Sucumbência_PJ }, viewModel.Processos.FirstOrDefault()?.PessoaInteressadoID ?? 0);


                viewModel.ResumoValorresRecuperacaoDeCredito = dividaAtivaTermoConfissaoApp.ObterResumoValorRecuperacaoCredito(viewModel.IdsProcessos,
                        UsuarioLogado)?.ResumoValorresRecuperacaoDeCredito;
            }

            return viewModel;
        }
    }
}