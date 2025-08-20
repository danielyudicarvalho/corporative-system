namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa.Passo2;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using AutoMapper;
    using Cadastro.Componentes;
    using Commons.Util;
    using System.Web.Mvc;
    using static System.DateTime;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ObterEnderecoAutuadoPasso2(string cep, bool caixaPostal)
        {
            var viewModel = new DividaAtivaFisicaPasso2ViewModel
            {
                CadastrarCaixaPostal = caixaPostal,
                EnderecoAutuado = Mapper.Map<EnderecoFiscalizacaoViewModel>(new EnderecoController().ObterEnderecoViewModel(cep))
            };
            return PartialView("~/Views/DividaAtiva/Administrativa/Passo2/Endereco/_Endereco.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarEnderecoEcreaAutudadoPasso2(EnderecoFiscalizacaoViewModel enderecoFiscalizacaoViewModel)
        {
            var viewModel = new DividaAtivaFisicaPasso2ViewModel
            {
                EnderecoAutuado =  enderecoFiscalizacaoViewModel,
               CadastrarCaixaPostal = !string.IsNullOrWhiteSpace(enderecoFiscalizacaoViewModel.CaixaPostal)
        
            };
            return PartialView("~/Views/DividaAtiva/Administrativa/Passo2/Endereco/_EnderecoAutuado.cshtml", viewModel);
        }



        [PermissaoAcesso("Inserir", controller)]
        public JsonResult CalcularDataTermoInicialPasso2(string data)
        {
            var novaData = data.StrToDateTimeNull();
            return Json(!novaData.HasValue || novaData == MinValue ? string.Empty : _dividaAtivaAdmFisicaApp.CalcularDataTermoInicialPasso2(novaData.Value).ToShortDateString(), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult CalcularDataPrescricaoPasso2(string data)
        {
            var novaData = data.StrToDateTimeNull();
            return Json(!novaData.HasValue || novaData == MinValue ? string.Empty : novaData.Value.CalcularPrazoPrescricional().ToShortDateString(), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult CalcularValorAtualizadoMultaAIPasso2(string dataTermoInicial, string dataAutuacao, string valorMulta)
        {
            return Json(_dividaAtivaAdmFisicaApp.CalcularValorAtualizadoMultaAIPasso2(dataTermoInicial.StrToDateTimeNull() ?? MinValue, dataAutuacao.StrToDateTimeNull() ?? MinValue, valorMulta.StrToDecimalNull() ?? 0), JsonRequestBehavior.AllowGet);
        }
    }
}