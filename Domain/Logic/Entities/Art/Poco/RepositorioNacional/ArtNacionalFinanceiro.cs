namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Commons.Util;
    using System.Linq;

    public class ArtNacionalFinanceiro
    {
        public ArtNacionalFinanceiro(Art art)
        {
            if (art.TituloFinanceiro != null)
            {
                valor = art.TituloFinanceiro.Valor;
                nossonumero = art.TituloFinanceiro.Guias.LastOrDefault()?.Boleto?.NossoNumero;
                datapagto = art.TituloFinanceiro.ObterUltimaDataCreditoArquivoDeRetorno().ConverterDataFormatoDDMMYYY();
                valorpago = art.TituloFinanceiro.ValorPagoComArquivoDeRetornoSemDesconto;
            }

            isenta = art.EhIsenta;
            subjudice = art.EhSubjudice;
        }

        public decimal? valor { get; set; }
        public decimal? valorpago { get; set; }
        public string nossonumero { get; set; }
        public string datapagto { get; set; }
        public bool subjudice { get; set; }
        public bool isenta { get; set; }
    }
}