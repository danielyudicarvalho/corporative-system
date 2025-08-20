namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.CargoFuncao
{
    using Commons.Util;
    using System.Collections.Generic;

    public class ArtCargoFuncaoNacionalContrato
    {
        public ArtCargoFuncaoNacionalContrato(ContratanteArt contratanteArt)
        {

            datainicio = contratanteArt.VinculoContratual.DataInicio.ConverterDataFormatoDDMMYYY();
            datatermino = contratanteArt.VinculoContratual.PrevisaoTermino.ConverterDataFormatoDDMMYYY();
            vinculoContratual = new ArtCargoFuncaoNacionalVinculoContratual(contratanteArt.VinculoContratual);
            enderecos = ObterEndereco(contratanteArt.VinculoContratual);
            identificacoes = ObterIdentificacao(contratanteArt);
        }

        public string datainicio { get; set; }
        public string datatermino { get; set; }
        public ArtCargoFuncaoNacionalVinculoContratual vinculoContratual { get; set; }


        public List<ArtNacionalIdentificacao> identificacoes { get; set; }
        /// <summary>
        /// Preencher tipo do endereço Tipo 3
        /// </summary>
        public List<ArtNacionalEndereco> enderecos { get; set; }

        public List<ArtNacionalEndereco> ObterEndereco(VinculoContratual vinculoContratual)
        {
            return new List<ArtNacionalEndereco> { new ArtNacionalEndereco(vinculoContratual.EnderecoArt, 3) };
        }

        public List<ArtNacionalIdentificacao> ObterIdentificacao(ContratanteArt contratanteArt)
        {
            return new List<ArtNacionalIdentificacao> { new ArtNacionalIdentificacao(contratanteArt) };
        }
    }
}