namespace Wcf.Financeiro.Boleto.BB
{
    using Application.ViewModel.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB;
    using Newtonsoft.Json;
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    public partial class IntegracaoBancoDoBrasilService
    {
        public async Task<string> LiquidarBoletosAgendadosOuLiquidados(string chaveAcesso)
        {
            const string urlBaixarBoletoAgendadoOuLiquidadoBancoBrasilWbs = "BaixarBoletoAgendadoOuLiquidadoBancoBrasil";
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, urlBaixarBoletoAgendadoOuLiquidadoBancoBrasilWbs);
            if (!retorno.EhValido) return retorno.ObterMensagensPorExtenso();

            var token = await ObterToken();
            if (token == null) return "Não foi possível obter o token!";

            using (var httpClient = new HttpClient())
            {
                ConfigurarClientParaRequisicao(httpClient, token.access_token);

                try
                {
                    foreach (var boletoLista in _boletoBancoBrasilListaApp.ObterBoletosAgendadosOuLiquidadosNaoProcessados())
                    {
                        await BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boletoLista, httpClient, string.Empty);
                    }
                }
                catch (Exception e)
                {
                    _logger.Error(e);
                    return $"Não foi possível obter os boletos com pagamento agendado: {e.Message}";
                }
            }

            return string.Empty;
        }

        public async Task<string> LiquidarBoletoAgendadoOuLiquidado(string chaveAcesso, string nossoNumero, int usuarioID)
        {
            _usuarioLogado.UsuarioID = usuarioID;

            const string urlBaixarBoletoAgendadoOuLiquidadoBancoBrasilWbs = "BaixarBoletoAgendadoOuLiquidadoBancoBrasil";
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, urlBaixarBoletoAgendadoOuLiquidadoBancoBrasilWbs);
            if (!retorno.EhValido) return retorno.ObterMensagensPorExtenso();

            var token = await ObterToken();
            if (token == null) return "Não foi possível obter o token!";

            using (var httpClient = new HttpClient())
            {
                ConfigurarClientParaRequisicao(httpClient, token.access_token);
                var mensagemErro = $"Não foi possível obter o boleto nº {nossoNumero} no banco do brasil!";

                try
                {
                    return await BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(new ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel { NumeroBoletoBB = nossoNumero }, httpClient, mensagemErro);
                }
                catch (Exception e)
                {
                    _logger.Error(e);
                    return mensagemErro;
                }
            }
        }

        private async Task<string> BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel boletoLista, HttpClient httpClient, string mensagemErro)
        {
            var boletoDetalhe = await RetornoBoletoDetalheBB(boletoLista, httpClient, mensagemErro);
            if (boletoDetalhe.statusCode != HttpStatusCode.OK)
            {
                if (boletoLista.BoletoBancoBrasilListaID != 0) _boletoBancoBrasilListaApp.MarcarComoProcessadoNaoLiquidado(boletoLista.BoletoBancoBrasilListaID, boletoDetalhe.error, _usuarioLogado);

                return boletoDetalhe.error;
            }

            if (boletoLista.BoletoBancoBrasilListaID != 0)
                _boletoApp.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boletoLista, boletoDetalhe, _usuarioLogado);
            else
                _boletoApp.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boletoLista.NumeroBoletoBB, boletoDetalhe, _usuarioLogado);

            if (!_boletoApp.Entidade.EhValido) _boletoBancoBrasilListaApp.MarcarComoProcessadoNaoLiquidado(boletoLista.BoletoBancoBrasilListaID, _boletoApp.Entidade.ObterMensagensPorExtenso(), _usuarioLogado);

            return _boletoApp.Entidade.ObterMensagensPorExtenso();
        }
        private async Task<RetornoBoletoDetalheBB> RetornoBoletoDetalheBB(ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel boletoLista, HttpClient httpClient, string mensagemErro)
        {
            var boletoID = _boletoApp.ObterBoletoIDPorNossoNumero(boletoLista.NumeroBoletoBB) ?? 0;
            var retorno = new RetornoBoletoDetalheBB { BoletoID = boletoID };

            var codigoConvenio = _boletoApp.ObterCodigoConvenioPorNossoNumero(boletoLista.NumeroBoletoBB);
            if (!codigoConvenio.HasValue)
            {
                retorno.statusCode = HttpStatusCode.InternalServerError;
                retorno.error = $"Não foi possível obter o código do convênio do boleto nº {boletoLista.NumeroBoletoBB}";
                return retorno;
            }

            boletoLista.CodigoConvenio = codigoConvenio.Value;
            var url = $"{urlApiBancoDoBrasil}/{boletoLista.NumeroBoletoBB}?gw-dev-app-key={developer_application_key}&numeroConvenio={boletoLista.CodigoConvenio}";

            _boletoBancoBrasilLogApiApp.InserirLog(boletoID, BoletoBancoBrasilLogApi.AcaoDetalhar, JsonConvert.SerializeObject(boletoLista), url, _usuarioLogado);

            var resposta = await httpClient.GetAsync(url);

            try
            {
                retorno = await resposta.Content.ReadAsAsync<RetornoBoletoDetalheBB>();
                retorno.BoletoID = boletoID;
                _boletoBancoBrasilLogApiApp.InserirLog(boletoID, BoletoBancoBrasilLogApi.AcaoDetalhar, JsonConvert.SerializeObject(retorno), url, resposta.StatusCode, _usuarioLogado);
                retorno.BoletoBancoBrasilLogApiID = _boletoBancoBrasilLogApiApp.Entidade.BoletoBancoBrasilLogApiID;
                retorno.statusCode = resposta.StatusCode;

                if (resposta.StatusCode == HttpStatusCode.OK) return retorno;

                retorno.error = mensagemErro;
                return retorno;
            }
            catch (Exception e)
            {
                _logger.Error(e);
                _boletoBancoBrasilLogApiApp.InserirLog(boletoID, BoletoBancoBrasilLogApi.AcaoDetalhar, JsonConvert.SerializeObject(resposta), url, resposta.StatusCode, _usuarioLogado);

                retorno.BoletoBancoBrasilLogApiID = _boletoBancoBrasilLogApiApp.Entidade.BoletoBancoBrasilLogApiID;
                retorno.statusCode = HttpStatusCode.InternalServerError;
                retorno.error = mensagemErro;
                return retorno;
            }
        }
    }
}