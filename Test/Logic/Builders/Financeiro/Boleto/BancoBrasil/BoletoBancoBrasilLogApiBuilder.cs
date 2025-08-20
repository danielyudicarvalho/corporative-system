namespace Test.Logic.Builders.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using System;
    using System.Net;

    internal class BoletoBancoBrasilLogApiBuilder
    {
        private int _boletoBancoBrasilLogApiID;
        private int? _boletoID;
        private string _acao;
        private string _json;
        private string _url;
        private HttpStatusCode? _statusCode;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;

        internal static BoletoBancoBrasilLogApiBuilder CriarUmNovoLog()
        {
            return new BoletoBancoBrasilLogApiBuilder();
        }

        internal BoletoBancoBrasilLogApiBuilder ComBoletoBancoBrasilLogApiID(int boletoBancoBrasilLogApiID)
        {
            _boletoBancoBrasilLogApiID = boletoBancoBrasilLogApiID;
            return this;
        }

        internal BoletoBancoBrasilLogApiBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal BoletoBancoBrasilLogApiBuilder ComAcao(string acao)
        {
            _acao = acao;
            return this;
        }

        internal BoletoBancoBrasilLogApiBuilder ComJson(string json)
        {
            _json = json;
            return this;
        }

        internal BoletoBancoBrasilLogApiBuilder ComUrl(string url)
        {
            _url = url;
            return this;
        }

        internal BoletoBancoBrasilLogApiBuilder ComStatusCode(HttpStatusCode statusCode)
        {
            _statusCode = statusCode;
            return this;
        }
        internal BoletoBancoBrasilLogApiBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal BoletoBancoBrasilLogApiBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal BoletoBancoBrasilLogApi Criar()
        {
            return new BoletoBancoBrasilLogApi
            {
                Acao = _acao,
                StatusCode = _statusCode,
                BoletoBancoBrasilLogApiID = _boletoBancoBrasilLogApiID,
                DataCadastro = _dataCadastro,
                Json = _json,
                Url = _url,
                UsuarioCadastroID = _usuarioCadastroID,
                BoletoID = _boletoID
            };
        }
    }
}