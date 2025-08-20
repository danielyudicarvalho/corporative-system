using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa;

namespace Test.Logic.Builders.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB;
    using System.Collections.Generic;
    using System.Net;

    public class BaixaBoletoBBBuilder
    {
        private int boletoID;
        private HttpStatusCode statusCode;
        private string nossoNumero;
        private string numeroConvenio;
        private string numeroContratoCobranca;
        private string dataBaixa;
        private string horarioBaixa;
        private List<RetornoErroBoletoBB> errors = new List<RetornoErroBoletoBB>();

        public static BaixaBoletoBBBuilder CriarUmaNovaBaixaBB()
        {
            return new BaixaBoletoBBBuilder();
        }

        public BaixaBoletoBBBuilder ComBoletoID(int boletoID)
        {
            this.boletoID = boletoID;
            return this;
        }

        public BaixaBoletoBBBuilder ComStatusCode(HttpStatusCode statusCode)
        {
            this.statusCode = statusCode;
            return this;
        }

        public BaixaBoletoBBBuilder ComNossoNumero(string nossoNumero)
        {
            this.nossoNumero = nossoNumero;
            return this;
        }

        public BaixaBoletoBBBuilder ComNumeroConvenio(string numeroConvenio)
        {
            this.numeroConvenio = numeroConvenio;
            return this;
        }

        public BaixaBoletoBBBuilder ComNumeroContratoCobranca(string numeroContratoCobranca)
        {
            this.numeroContratoCobranca = numeroContratoCobranca;
            return this;
        }

        public BaixaBoletoBBBuilder ComDataBaixa(string dataBaixa)
        {
            this.dataBaixa = dataBaixa;
            return this;
        }
        public BaixaBoletoBBBuilder ComHorarioBaixa(string horarioBaixa)
        {
            this.horarioBaixa = horarioBaixa;
            return this;
        }

        public BaixaBoletoBBBuilder ComMensagem(string code, string message)
        {
            errors.Add(new RetornoErroBoletoBB { message = message, code = code });
            return this;
        }

        public RetornoBaixaBoletoBB Criar()
        {
            return new RetornoBaixaBoletoBB
            {
                BoletoID = boletoID,
                statusCode = statusCode,
                numeroConvenio = numeroConvenio,
                nossoNumero = nossoNumero,
                numeroContratoCobranca = numeroContratoCobranca,
                dataBaixa = dataBaixa,
                horarioBaixa = horarioBaixa,
                errors = errors
            };
        }
    }
}
