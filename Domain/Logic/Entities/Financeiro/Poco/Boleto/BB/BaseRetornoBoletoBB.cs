namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB
{
    using System.Linq;
    using System.Collections.Generic;
    using System.Net;
    public abstract class BaseRetornoBoletoBB
    {
        /// <summary>
        /// Código do estado do erro.
        /// </summary>
        public HttpStatusCode statusCode { get; set; }

        /// <summary>
        /// Tipo do erro.
        /// </summary>
        public string error { get; set; }

        /// <summary>
        /// Mensagem do erro.
        /// </summary>
        public string message { get; set; }

        public List<RetornoErroBoletoBB> erros { get; set; } = new List<RetornoErroBoletoBB>();
        public List<RetornoErroBoletoBB> errors { get; set; } =new List<RetornoErroBoletoBB>();
        /// <summary>
        /// Atributos do erro.
        /// </summary>
        public List<RetornoAttributesBoletoBB> attributes = new List<RetornoAttributesBoletoBB>();

        public List<RetornoErroBoletoBB> ObterErrros()
        {
            return errors.Any() ? errors : erros;
        }
    }
}