namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Commons.Util;
    using ConstantTypes.Art.RepositorioNacional;
    using System;

    public class ArtNacionalHistorico
    {
        public ArtNacionalHistorico(ESituacaoArtNacional situacaoArtNacional, DateTime dataSituacao)
        {
            situacao = (int)situacaoArtNacional;
            data = dataSituacao.ConverterDataFormatoDDMMYYY();
        }

        public int situacao { get; set; }
        public string data { get; set; }
    }
}