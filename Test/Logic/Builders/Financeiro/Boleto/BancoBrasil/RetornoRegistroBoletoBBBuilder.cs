namespace Test.Logic.Builders.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro;
    using System.Collections.Generic;
    using System.Net;

    public class RetornoRegistroBoletoBBBuilder
    {
        private int boletoID;
        private HttpStatusCode statusCode;
        private string codigoBarraNumerico;
        private List<RetornoErroBoletoBB> errors = new List<RetornoErroBoletoBB>();

        public static RetornoRegistroBoletoBBBuilder CriarUmNovoRetornoRegistroBoletoBBBuilder()
        {
            return new RetornoRegistroBoletoBBBuilder();
        }

        public RetornoRegistroBoletoBBBuilder ComBoletoID(int boletoID)
        {
            this.boletoID = boletoID;
            return this;
        }

        public RetornoRegistroBoletoBBBuilder ComStatusCode(HttpStatusCode statusCode)
        {
            this.statusCode = statusCode;
            return this;
        }

        public RetornoRegistroBoletoBBBuilder ComCodigoBarraNumerico(string codigoBarraNumerico)
        {
            this.codigoBarraNumerico = codigoBarraNumerico;
            return this;
        }

        public RetornoRegistroBoletoBBBuilder ComMensagem(string code, string message)
        {
            errors.Add(new RetornoErroBoletoBB { message = message, code = code });
            return this;
        }

        public RetornoRegistroBoletoBB Criar()
        {
            return new RetornoRegistroBoletoBB { BoletoID = boletoID,codigoBarraNumerico = codigoBarraNumerico,statusCode = statusCode, errors = errors };
        }
    }
}
