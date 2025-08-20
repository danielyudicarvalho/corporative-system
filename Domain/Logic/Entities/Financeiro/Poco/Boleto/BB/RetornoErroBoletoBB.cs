namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB
{
    public class RetornoErroBoletoBB
    {
        public string codigoMensagem { get; set; }
        public string versaoMensagem { get; set; }
        public string textoMensagem { get; set; }
        public string codigoRetorno { get; set; }

        public string codigo { get; set; }
        public string versao { get; set; }
        public string mensagem { get; set; }
        public string ocorrencia { get; set; }

        /// <summary>
        /// Código e versão do erro.
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// Mensagem de erro.
        /// </summary>
        public string message { get; set; }



        public string ObterCodigo()
        {
            if (!string.IsNullOrEmpty(codigoMensagem))
                return codigoMensagem;

            if (!string.IsNullOrEmpty(codigo))
                return codigo;

            if (!string.IsNullOrEmpty(code))
                return code;

            return codigoRetorno;
        }

        public string ObterMensagem()
        {
            if (!string.IsNullOrEmpty(textoMensagem))
                return textoMensagem;

            if (!string.IsNullOrEmpty(mensagem))
                return mensagem;

            if (!string.IsNullOrEmpty(message))
                return message;

            return ocorrencia;
        }

    }
}