namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.ObraServico
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art.RepositorioNacional;
    using System.Collections.Generic;
    using System.Linq;

    public class ArtObraServicoNacionalContrato
    {
        public ArtObraServicoNacionalContrato(ContratanteArt contratanteArt)
        {
            datacelebracao = contratanteArt.ObraServicoArt.DataCelebracaoContrato.ConverterDataFormatoDDMMYYY();
            datainicio = contratanteArt.ObraServicoArt.DataInicio.ConverterDataFormatoDDMMYYY();
            datatermino = contratanteArt.ObraServicoArt.PrevisaoTermino.ConverterDataFormatoDDMMYYY();
            numero = contratanteArt.ObraServicoArt.NumeroContrato ?? contratanteArt.ObraServicoArt.NumeroConvenio;
            valor = contratanteArt.ObraServicoArt.CustoObraValorContrato;
            finalidade = contratanteArt.ObraServicoArt?.FinalidadeArt?.CodigoCONFEA;

            if (contratanteArt.ObraServicoArt.CodigoObraPublica.HasValue)
                codobrapublica = contratanteArt.ObraServicoArt.CodigoObraPublica.Value.ToString();

            if (contratanteArt.ObraServicoArt.TipoAcaoInstitucionalValorID.HasValue)
                acaoinstitucional = ObterAcaoInstitucional(contratanteArt.ObraServicoArt.TipoAcaoInstitucionalValorID.Value);

            PreencherEnderecos(contratanteArt.ObraServicoArt.Enderecos.ToList());
            PreencherIdentificacoes(contratanteArt);
        }

        public string datacelebracao { get; set; }
        public string datainicio { get; set; }
        public string datatermino { get; set; }
        public string numero { get; set; }
        public decimal valor { get; set; }
        public int? acaoinstitucional { get; set; }
        public string codobrapublica { get; set; }
        public int? finalidade { get; set; }

        public List<ArtNacionalIdentificacao> identificacoes { get; set; }

        /// <summary>
        /// Preencher o tipo do endereço com 1
        /// </summary>
        public List<ArtNacionalEndereco> enderecos { get; set; }

        private int ObterAcaoInstitucional(ETipoAcaoInstitucional artTipoAcaoInstitucionalValorID)
        {
            if (artTipoAcaoInstitucionalValorID == ETipoAcaoInstitucional.AGRICULTURA_FAMILIAR)
                return (int)EAcaoInconstitucionalArtNacional.Agricultura_familiar;

            if (artTipoAcaoInstitucionalValorID == ETipoAcaoInstitucional.CALAMIDADE_PÚBLICA)
                return (int)EAcaoInconstitucionalArtNacional.Calamidade_Pública;

            if (artTipoAcaoInstitucionalValorID == ETipoAcaoInstitucional.CONVÊNIO_DO_CREA)
                return (int)EAcaoInconstitucionalArtNacional.Convênio_do_Crea;

            if (artTipoAcaoInstitucionalValorID == ETipoAcaoInstitucional.ENTIDADE_BENEFICENTE)
                return (int)EAcaoInconstitucionalArtNacional.Entidade_Beneficente;

            if (artTipoAcaoInstitucionalValorID == ETipoAcaoInstitucional.MORADIA_POPULAR)
                return (int)EAcaoInconstitucionalArtNacional.Moradia_Popular;

            if (artTipoAcaoInstitucionalValorID == ETipoAcaoInstitucional.ORGÃO_PUBLICO)
                return (int)EAcaoInconstitucionalArtNacional.Órgão_Público;

            return 0;
        }
        private void PreencherEnderecos(List<EnderecoArt> enderecosObraServico)
        {
            enderecos = new List<ArtNacionalEndereco>(enderecosObraServico.Select(e => new ArtNacionalEndereco(e, 1)));
        }
        private void PreencherIdentificacoes(ContratanteArt contratanteArt)
        {
            identificacoes = new List<ArtNacionalIdentificacao> { new ArtNacionalIdentificacao(contratanteArt), new ArtNacionalIdentificacao(contratanteArt.ObraServicoArt) };
        }
    }
}