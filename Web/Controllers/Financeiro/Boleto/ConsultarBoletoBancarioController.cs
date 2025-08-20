namespace MVC.Controllers.Financeiro.Boleto
{
    using Application.ViewModel.Financeiro.Boleto.WbsBancos;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB;
    using IntegracaoBancoDoBrasilService;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Net;
    using System.Web.Mvc;
    using System.Xml;
    using TransmitirBoletoCaixaService;

    public partial class BoletoController
    {
        [HttpGet, PermissaoAcesso("ConsultarBoletoTransmitido", controller)]
        public ActionResult ConsultarBoletoTransmitido()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Financeiro/Boleto/Transmissao/Consulta/Consulta.cshtml");
        }

        [HttpPost, PermissaoAcesso("ConsultarBoletoTransmitido", controller)]
        public ActionResult ConsultarBoletoTransmitido(ConsultaBoletoTransmitidoBancoViewModel viewModel)
        {
            var boleto = _boletoApp.ObterPorNossoNumero(viewModel.NossoNumero);
            if (boleto == null) return AlertErro(new List<Mensagem> { new Mensagem($"O boleto nº {viewModel.NossoNumero} não foi encontrado!", ETipoMensagem.ERRO) });

            viewModel.Banco = boleto.BancoID.Descricao();
            if (boleto.BancoID == EBanco.BANCO_DO_BRASIL_S__________A__________)
            {
                var wcfBancoDoBrasil = new IntegracaoBancoDoBrasilServiceClient();
                viewModel.RetornoConsulta = wcfBancoDoBrasil.ConsultaBoletoTransmitido(boleto.NossoNumero, UsuarioLogado.UsuarioID);
                var boletoDetalhe = JsonConvert.DeserializeObject<RetornoBoletoDetalheBB>(viewModel.RetornoConsulta);

                if (boletoDetalhe.statusCode != HttpStatusCode.OK) return AlertErro(new List<Mensagem> { new Mensagem(boletoDetalhe.error, ETipoMensagem.ERRO) });

                viewModel.RetornoConsulta = JsonConvert.SerializeObject(boletoDetalhe);
                return PartialView("~/Views/Financeiro/Boleto/Transmissao/Consulta/_ResultadoConsulta.cshtml", viewModel);
            }

            var wcfCaixa = new TransmitirBoletoCaixaServiceClient();
            var consultarBoletoCaixa = wcfCaixa.ConsultarBoletoCaixa(WebConfig.ChaveDeAcessoUsuarioWbsCrea, viewModel.NossoNumero);
            var doc = new XmlDocument();
            doc.LoadXml(consultarBoletoCaixa);
            viewModel.RetornoConsulta = JsonConvert.SerializeXmlNode(doc);
            return PartialView("~/Views/Financeiro/Boleto/Transmissao/Consulta/_ResultadoConsulta.cshtml", viewModel);
        }
    }
}