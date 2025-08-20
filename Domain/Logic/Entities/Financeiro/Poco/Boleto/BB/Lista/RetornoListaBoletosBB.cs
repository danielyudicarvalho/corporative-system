namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Lista
{
    using System.Collections.Generic;

    public class RetornoListaBoletosBB : BaseRetornoBoletoBB
    {
        /// <summary>
        /// example: s
        /// Indicador de que a consulta resultou em uma quantidade superior a 300 boletos(capacidade de resposta por requisição do serviço).
        /// Uma nova requisição, nos mesmos moldes, deve ser feita para consultar o restante dos boletos.
        /// Para tanto, deverá ser utilizado o valor informado no atributo "Número Último Registro" como valor inicial da próxima consulta.
        /// </summary>
        public string indicadorContinuidade { get; set; }

        /// <summary>
        /// example: 300 Quantidade de boletos que atendem os critérios da requisição.
        /// </summary>
        public int quantidadeRegistros { get; set; }

        /// <summary>
        /// example: 300 Número do último registro apresentado pela lista, que poderá ser utilizado como parâmetro inicial de uma nova requisição para consultar os boletos restantes.
        /// </summary>
        public int proximoIndice { get; set; }

        public List<RetornoListaBoletoBB> boletos { get; set; } = new List<RetornoListaBoletoBB>();
    }
}