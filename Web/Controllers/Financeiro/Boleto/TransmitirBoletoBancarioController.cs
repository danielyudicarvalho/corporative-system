namespace MVC.Controllers.Financeiro.Boleto
{
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.ViewModel.Financeiro.Boleto.WbsBancos;
    using Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Financeiro;
    using IntegracaoBancoDoBrasilService;
    using System.Web.Mvc;
    using TransmitirBoletoCaixaService;

    public partial class BoletoController
    {
        private readonly ITransmitirBoletoApplication _transmitirBoletoApp;

        [HttpGet, PermissaoAcesso("TransmitirBoleto", controller)]
        public ActionResult TransmitirBoleto()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Financeiro/Boleto/Transmissao/Transmitir.cshtml");
        }

        [HttpPost, PermissaoAcesso("TransmitirBoleto", controller)]
        public ActionResult TransmitirBoleto(TransmissaoBoletoBancoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var boletos = _transmitirBoletoApp.ObterBoletosAguardandoTransmissao(viewModel);

            switch (viewModel.EBanco)
            {
                case EBancoFiltroPesquisa.CAIXA_ECONOMICA_FEDERAL:
                    {
                        var transmitirBoletoCaixa = new TransmitirBoletoCaixaServiceClient();
                        boletos.ForEach(boletoWbsCaixaViewModel =>
                        {
                            boletoWbsCaixaViewModel.OperacaoTransmissaoBoleto = viewModel.OperacaoTransmissaoBoleto ?? 0;
                            Transmitir(boletoWbsCaixaViewModel, transmitirBoletoCaixa);
                        });
                        break;
                    }
                case EBancoFiltroPesquisa.BANCO_DO_BRASIL_S__________A__________:
                    {
                        var transmitirBoletoBB = new IntegracaoBancoDoBrasilServiceClient();
                        boletos.ForEach(boletoWbsBBViewModel =>
                        {
                            boletoWbsBBViewModel.OperacaoTransmissaoBoleto = viewModel.OperacaoTransmissaoBoleto ?? 0;
                            Transmitir(boletoWbsBBViewModel, transmitirBoletoBB);
                        });
                        break;
                    }
            }

            return PartialView("~/Views/Financeiro/Boleto/Transmissao/_ResultadoTransmissaoBoletos.cshtml", boletos);
        }

        [HttpPost, PermissaoAcesso("TransmitirBoleto", controller)]
        public ActionResult PesquisarBoletosParaEnvioTransmissao(TransmissaoBoletoBancoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = viewModel ?? new TransmissaoBoletoBancoViewModel();
            viewModel = _transmitirBoletoApp.ObterBoletosAguardandoTransmissaoParaIndex(viewModel);
            

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/Financeiro/Boleto/Transmissao/_ResultadoPesquisa.cshtml", viewModel);
        }

        private void Transmitir(BoletoWbsBancoViewModel boletoWbsCaixaViewModel, TransmitirBoletoCaixaServiceClient transmitirBoletoCaixa)
        {
            switch (boletoWbsCaixaViewModel.OperacaoTransmissaoBoleto)
            {
                case EOperacaoTransmissaoBoletoBanco.Incluir:
                    boletoWbsCaixaViewModel.Transmitiu = transmitirBoletoCaixa.TransmitirBoleto(boletoWbsCaixaViewModel.BoletoID, UsuarioLogado.UsuarioID, Configuracao.ChaveDeAcessoUsuarioWbsCrea);
                    break;
                case EOperacaoTransmissaoBoletoBanco.Alterar:
                    boletoWbsCaixaViewModel.Transmitiu = transmitirBoletoCaixa.TransmitirBoletoSegundaVia(boletoWbsCaixaViewModel.BoletoID, UsuarioLogado.UsuarioID, Configuracao.ChaveDeAcessoUsuarioWbsCrea);
                    break;
                case EOperacaoTransmissaoBoletoBanco.Cancelar:
                    boletoWbsCaixaViewModel.Transmitiu = transmitirBoletoCaixa.TransmitirBoletoCancelado(boletoWbsCaixaViewModel.BoletoID, UsuarioLogado.UsuarioID, Configuracao.ChaveDeAcessoUsuarioWbsCrea);
                    break;
            }
        }
        private void Transmitir(BoletoWbsBancoViewModel boletoWbsBBViewModel, IntegracaoBancoDoBrasilServiceClient transmitirBoletoBB)
        {
            switch (boletoWbsBBViewModel.OperacaoTransmissaoBoleto)
            {
                case EOperacaoTransmissaoBoletoBanco.Incluir:
                    boletoWbsBBViewModel.Transmitiu = transmitirBoletoBB.TransmitirRegistroBoleto(Configuracao.ChaveDeAcessoUsuarioWbsCrea, boletoWbsBBViewModel.BoletoID, UsuarioLogado.UsuarioID);
                    break;
                case EOperacaoTransmissaoBoletoBanco.Cancelar:
                    boletoWbsBBViewModel.Transmitiu = transmitirBoletoBB.TransmitirBaixaBoleto(Configuracao.ChaveDeAcessoUsuarioWbsCrea, boletoWbsBBViewModel.BoletoID, UsuarioLogado.UsuarioID);
                    break;
            }
        }
    }
}