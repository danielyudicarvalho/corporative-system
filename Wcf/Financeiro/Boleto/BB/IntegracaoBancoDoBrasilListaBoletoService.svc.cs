namespace Wcf.Financeiro.Boleto.BB
{
    using Application.ViewModel.Financeiro.Boleto.BancoBrasil;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Financeiro.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Lista;
    using Newtonsoft.Json;
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using static System.DateTime;

    public partial class IntegracaoBancoDoBrasilService
    {
        public async Task<string> ConsultaIntradiaria(string chaveAcesso)
        {
            const string urlConsultaIntradiariaBancoBrasilWbs = "ConsultaIntradiariaBancoBrasil";
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, urlConsultaIntradiariaBancoBrasilWbs);
            if (!retorno.EhValido) return await Task.Run(() => retorno.ObterMensagensPorExtenso());

            var token = await ObterToken();
            if (token == null) return await Task.Run(() => "Não foi possível obter o token!");

            using (var httpClient = new HttpClient())
            {
                ConfigurarClientParaRequisicao(httpClient, token.access_token);

                try
                {
                    foreach (var contaBancaria in _boletoApp.ObterContasBancariasDeBoletosPendentesNaoVencidosDoBancoDoBrasil())
                    {
                        var agencia = contaBancaria.AgenciaNumeroDigito.SoNumeros().StrToInt32();
                        var conta = contaBancaria.ContaNumeroDigito.SoNumeros().StrToInt32();
                        var consultaBoleto = ConfigurarConsultaListaBoletosBB(agencia, conta, EEstadoTituloCobrancaBancoBrasil.TITULO_AGENDADO, Today, Today);

                        var totalDeBoletosJaInseridos = _boletoBancoBrasilListaApp.ObterTotalDeBoletosJaInseridos(consultaBoleto);
                        if (totalDeBoletosJaInseridos > 300) consultaBoleto.indice = totalDeBoletosJaInseridos;

                        await RetornoConsulta(httpClient, consultaBoleto);
                    }
                }
                catch (Exception e)
                {
                    _logger.Error(e);
                    return $"Não foi possível obter os boletos com pagamento agendado: {e.Message}";
                }
            }

            return await Task.Run(() => string.Empty);
        }

        public async Task<string> ConsultaBoletosLiquidados(string chaveAcesso, DateTime dataInicioMovimento, DateTime dataFimMovimento)
        {
            const string urlConsultaBoletosLiquidadosBancoBrasilWbs = "ConsultaBoletosLiquidadosBancoBrasil";
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, urlConsultaBoletosLiquidadosBancoBrasilWbs);
            if (!retorno.EhValido) return await Task.Run(() => retorno.ObterMensagensPorExtenso());

            var token = await ObterToken();
            if (token == null) return await Task.Run(() => "Não foi possível obter o token!");

            using (var httpClient = new HttpClient())
            {
                ConfigurarClientParaRequisicao(httpClient, token.access_token);

                try
                {
                    foreach (var contaBancaria in _boletoApp.ObterContasBancariasDeBoletosPendentesNaoVencidosDoBancoDoBrasil())
                    {
                        var agencia = contaBancaria.AgenciaNumeroDigito.SoNumeros().StrToInt32();
                        var conta = contaBancaria.ContaNumeroDigito.SoNumeros().StrToInt32();
                        var consultaBoleto = ConfigurarConsultaListaBoletosBB(agencia, conta, EEstadoTituloCobrancaBancoBrasil.LIQUIDADO, dataInicioMovimento, dataFimMovimento);

                        var retornoListaBoletosBB = await RetornoConsulta(httpClient, consultaBoleto);
                        while (retornoListaBoletosBB != null && retornoListaBoletosBB.indicadorContinuidade == "S")
                        {
                            consultaBoleto.indice += retornoListaBoletosBB.boletos.Count;
                            retornoListaBoletosBB = await RetornoConsulta(httpClient, consultaBoleto);
                        }
                    }
                }
                catch (Exception e)
                {
                    _logger.Error(e);
                    return $"Não foi possível obter os boletos liquidados: {e.Message}";
                }
            }

            return await Task.Run(() => string.Empty);
        }

        public async Task<string> ConsultaBoletoTransmitido(string nossoNumero, int usuarioID)
        {
            _usuarioLogado.UsuarioID = usuarioID;
            var boletoDetalhe = new RetornoBoletoDetalheBB();

            var token = await ObterToken();
            if (token == null)
            {
                boletoDetalhe.statusCode = HttpStatusCode.InternalServerError;
                boletoDetalhe.error = "Não foi possível obter o token!";
                return JsonConvert.SerializeObject(boletoDetalhe);
            }

            using (var httpClient = new HttpClient())
            {
                ConfigurarClientParaRequisicao(httpClient, token.access_token);
                var mensagemErro = $"Não foi possível obter o boleto nº {nossoNumero} no banco do brasil!";

                try
                {
                    boletoDetalhe = await RetornoBoletoDetalheBB(new ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel { NumeroBoletoBB = nossoNumero }, httpClient, mensagemErro);
                    return JsonConvert.SerializeObject(boletoDetalhe);
                }
                catch (Exception e)
                {
                    _logger.Error(e);
                    boletoDetalhe.statusCode = HttpStatusCode.InternalServerError;
                    boletoDetalhe.error = mensagemErro;
                    return JsonConvert.SerializeObject(boletoDetalhe);
                }
            }
        }

        private ConsultaListaBoletosBB ConfigurarConsultaListaBoletosBB(int agencia, int conta, EEstadoTituloCobrancaBancoBrasil codigoEstadoTituloCobranca, DateTime dataInicioMovimento, DateTime dataFimMovimento)
        {
            //Situação do boleto. Campo obrigatoriamente MAIÚSCULO. Domínios: A - Em Ser B - Baixados/Protestados/Liquidados
            const string indicadorSituacaoConsultaBoletoIntradiaria = "B";

            return new ConsultaListaBoletosBB(indicadorSituacaoConsultaBoletoIntradiaria, agencia, conta)
            {
                codigoEstadoTituloCobranca = codigoEstadoTituloCobranca,
                dataInicioMovimento = dataInicioMovimento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto(),
                dataFimMovimento = dataFimMovimento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto()
            };
        }
        private async Task<RetornoListaBoletosBB> RetornoConsulta(HttpClient httpClient, ConsultaListaBoletosBB consultaBoleto)
        {
            RetornoListaBoletosBB retornoListaBoletosBB = null;
            var url = $"{urlApiBancoDoBrasilListaBoletos}{consultaBoleto.MontarParametros()}";

            _boletoBancoBrasilLogApiApp.InserirLog(BoletoBancoBrasilLogApi.AcaoListar, JsonConvert.SerializeObject(consultaBoleto), url, _usuarioLogado);

            var resposta = await httpClient.GetAsync(url);

            try
            {
                retornoListaBoletosBB = await resposta.Content.ReadAsAsync<RetornoListaBoletosBB>();
                _boletoBancoBrasilLogApiApp.InserirLog(BoletoBancoBrasilLogApi.AcaoListar, JsonConvert.SerializeObject(retornoListaBoletosBB), url, resposta.StatusCode, _usuarioLogado);

                if (resposta.StatusCode == HttpStatusCode.OK) _boletoBancoBrasilListaApp.InserirBoletos(retornoListaBoletosBB, consultaBoleto, _usuarioLogado);
            }
            catch (Exception e)
            {
                _logger.Error(e);
                _boletoBancoBrasilLogApiApp.InserirLog(BoletoBancoBrasilLogApi.AcaoListar, JsonConvert.SerializeObject(resposta), url, resposta.StatusCode, _usuarioLogado);
            }

            return retornoListaBoletosBB;
        }
    }
}