namespace Wcf.Financeiro.Boleto.BB
{
    using Application.ViewModel.Financeiro.Boleto.WbsBancos;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB;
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
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro;
    public partial class IntegracaoBancoDoBrasilService
    {
        public async Task<string> TransmitirBaixaBoletos(string chaveAcesso)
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
                    OperacaoTransmissaoBoleto = EOperacaoTransmissaoBoletoBanco.Cancelar,
                    EBanco = EBancoFiltroPesquisa.BANCO_DO_BRASIL_S__________A__________,
                    Quantidade = 30,
                });

            if (!boletos.Any())
                return await Task.Run(() => "Não foi encontrado boletos aguardando transmissão de baixa");

            var token = await ObterToken();
            if (token == null) return await Task.Run(() => "Não foi possível obter o token!");

            transmitirBoletoApp.MarcarParaEmTransmissao(boletos.Select(x => x.BoletoID).ToList());

            var msg = string.Empty;
            int totalTransmitido = 0;
            int totalNaoTransmitido = 0;

            foreach (var boleto in boletos)
            {
                var retornoRegistro = await BaixaBoletoBB(token, boleto);
                transmitirBoletoApp.Baixar(retornoRegistro, boleto.BoletoID, _usuarioLogado);
                if (!retornoRegistro.errors.Any())
                    totalTransmitido++;
                else
                    totalNaoTransmitido++;
            }

            if (totalTransmitido > 0)
                msg = $"{totalTransmitido} boletos foram transmitidos a baixa para o BB.";

            if (totalNaoTransmitido > 0)
                msg += $" {totalNaoTransmitido} boletos não foram transmitidos a baixa para o BB.";

            return await Task.Run(() => msg);
        }

        public async Task<bool> TransmitirBaixaBoleto(string chaveAcesso, int boletoID, int usuarioID)
        {
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, urlAcessoWbsCrea);
            if (!retorno.EhValido)
                return await Task.Run(() => retorno.EhValido);


            var token = await ObterToken();

            var boletos = transmitirBoletoApp.ObterBoletosAguardandoTransmissaoBancoDoBrasil(
                new TransmissaoBoletoBancoViewModel
                {
                    OperacaoTransmissaoBoleto = EOperacaoTransmissaoBoletoBanco.Cancelar,
                    EBanco = EBancoFiltroPesquisa.BANCO_DO_BRASIL_S__________A__________,
                    Quantidade = 30,
                    BoletoID = boletoID
                });

            if (!boletos.Any() || token == null)
                return await Task.Run(() => true);

            foreach (var boleto in boletos)
            {
                var retornoRegistro = await BaixaBoletoBB(token, boleto);
                transmitirBoletoApp.Baixar(retornoRegistro, boleto.BoletoID, _usuarioLogado);

                return await Task.Run(() =>  !string.IsNullOrEmpty(retornoRegistro.dataBaixa));
            }

            return await Task.Run(() => true);
        }

        private async Task<RetornoBaixaBoletoBB> BaixaBoletoBB(Token token, RegistroBoletoBB boleto)
        {
            RetornoBaixaBoletoBB retorno;

            using (var httpClient = new HttpClient())
            {
                ConfigurarClientParaRequisicao(httpClient, token.access_token);

                try
                {
                    var json = JsonConvert.SerializeObject(new RegistraBaixaBoletoBB(boleto.numeroConvenio));

                    _boletoBancoBrasilLogApiApp.InserirLog(boleto.BoletoID, BoletoBancoBrasilLogApi.AcaoBaixar, json, urlApiBancoDoBrasilBaixarBoleto(boleto.numeroTituloCliente), _usuarioLogado);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    var response = await httpClient.PostAsync(urlApiBancoDoBrasilBaixarBoleto(boleto.numeroTituloCliente), content);

                    retorno = await response.Content.ReadAsAsync<RetornoBaixaBoletoBB>();
                    retorno.statusCode = response.StatusCode;

                    _boletoBancoBrasilLogApiApp.InserirLog(boleto.BoletoID, BoletoBancoBrasilLogApi.AcaoBaixar, JsonConvert.SerializeObject(retorno), urlApiBancoDoBrasilBaixarBoleto(boleto.numeroTituloCliente), response.StatusCode, _usuarioLogado);

                    return retorno;
                }

                catch (Exception e)
                {
                    _logger.Error(e);

                    retorno = new RetornoBaixaBoletoBB
                    {
                        statusCode = HttpStatusCode.InternalServerError,
                        errors = new List<RetornoErroBoletoBB>
                        {
                            new RetornoErroBoletoBB
                            {
                                code = "-1",
                                message = $"Não foi possível registrar a baixa do boleto {boleto.numeroTituloCliente}: {e.Message}"
                            }
                        }
                    };

                }
            }

            return retorno;
        }
    }
}