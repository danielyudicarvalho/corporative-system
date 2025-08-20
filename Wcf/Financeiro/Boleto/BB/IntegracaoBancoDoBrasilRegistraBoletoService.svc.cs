namespace Wcf.Financeiro.Boleto.BB
{
    using Application.ViewModel.Financeiro.Boleto.WbsBancos;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro;
    using Domain.Logic.Entities.Poco.Autenticacao;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;

    public partial class IntegracaoBancoDoBrasilService
    {
        public async Task<string> TransmitirRegistroBoletos(string chaveAcesso)
        {
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, urlAcessoWbsCrea);
            if (!retorno.EhValido)
            {
                _logger.Info(retorno.ObterMensagensPorExtenso());
                return await Task.Run(() => retorno.ObterMensagensPorExtenso());
            }

            transmitirBoletoApp.DesmarcarBoletosTravadosEmTransmissao(EBanco.BANCO_DO_BRASIL_S__________A__________);

            var boletos = transmitirBoletoApp.ObterBoletosAguardandoTransmissaoBancoDoBrasil(
                new TransmissaoBoletoBancoViewModel
                {
                    OperacaoTransmissaoBoleto = EOperacaoTransmissaoBoletoBanco.Incluir,
                    EBanco = EBancoFiltroPesquisa.BANCO_DO_BRASIL_S__________A__________,
                    Quantidade = 30
                });

            if (!boletos.Any())
                return await Task.Run(() => "Não foi encontrado boletos aguardando transmissão");

            var token = await ObterToken();
            if (token == null) return await Task.Run(() => "Não foi possível obter o token!");

            transmitirBoletoApp.MarcarParaEmTransmissao(boletos.Select(x => x.BoletoID).ToList());

            var msg = string.Empty;
            int totalTransmitido = 0;
            int totalNaoTransmitido = 0;

            foreach (var boleto in boletos)
            {
                var retornoRegistro = await RegistrarBoletoBB(token, boleto);
                transmitirBoletoApp.Transmitir(retornoRegistro, boleto.BoletoID, _usuarioLogado);
                if (retornoRegistro.codigoBarraNumerico != null)
                    totalTransmitido++;
                else
                    totalNaoTransmitido++;
            }

            if (totalTransmitido > 0)
                msg = $"{totalTransmitido} boletos foram transmitidos para o BB.";

            if (totalNaoTransmitido > 0)
                msg += $" {totalNaoTransmitido} boletos não foram transmitidos para o BB.";

            return await Task.Run(() => msg);

        }

        public async Task<bool> TransmitirRegistroBoleto(string chaveAcesso, int boletoID, int usuarioID)
        {
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, urlAcessoWbsCrea);
            if (!retorno.EhValido)
            {
                _logger.Info(retorno.ObterMensagensPorExtenso());
                return await Task.Run(() => false);
            }

            var token = await ObterToken();

            var boleto = transmitirBoletoApp.ObterBoletoPendenteAguardandoTransmissaoDoBancoDoBrasil(boletoID);

            if (!boleto.EhValido || token == null) return await Task.Run(() => false);

            if (!transmitirBoletoApp.MarcarParaEmTransmissao(new List<int> { boletoID })) return false;

            var retornoRegistro = await RegistrarBoletoBB(token, boleto);

            _usuarioLogado.UsuarioID = usuarioID;

            transmitirBoletoApp.Transmitir(retornoRegistro, boleto.BoletoID, _usuarioLogado);

            return await Task.Run(() => retornoRegistro.codigoBarraNumerico != null);
        }

        private async Task<RetornoRegistroBoletoBB> RegistrarBoletoBB(Token token, RegistroBoletoBB boleto)
        {
            RetornoRegistroBoletoBB retorno;

            using (var httpClient = new HttpClient())
            {
                ConfigurarClientParaRequisicao(httpClient, token.access_token);

                try
                {
                    var json = JsonConvert.SerializeObject(boleto);

                    _boletoBancoBrasilLogApiApp.InserirLog(boleto.BoletoID, BoletoBancoBrasilLogApi.AcaoRegistrar, json, urlApiBancoDoBrasilResgistraBoletos, _usuarioLogado);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    var response = await httpClient.PostAsync(urlApiBancoDoBrasilResgistraBoletos, content);

                    retorno = await response.Content.ReadAsAsync<RetornoRegistroBoletoBB>();
                    retorno.statusCode = response.StatusCode;

                    _boletoBancoBrasilLogApiApp.InserirLog(boleto.BoletoID, BoletoBancoBrasilLogApi.AcaoRegistrar, JsonConvert.SerializeObject(retorno), urlApiBancoDoBrasilResgistraBoletos, response.StatusCode, _usuarioLogado);

                }

                catch (Exception e)
                {
                    _logger.Error(e);

                    retorno = new RetornoRegistroBoletoBB
                    {
                        statusCode = HttpStatusCode.InternalServerError,
                        errors = new List<RetornoErroBoletoBB>
                            {
                                new RetornoErroBoletoBB
                                {
                                    code = "-1",
                                    message = $"Não foi possível registrar o boleto {boleto.numeroTituloBeneficiario}: {e.Message}"
                                }
                            }
                    };
                }
            }

            return retorno;
        }
    }
}