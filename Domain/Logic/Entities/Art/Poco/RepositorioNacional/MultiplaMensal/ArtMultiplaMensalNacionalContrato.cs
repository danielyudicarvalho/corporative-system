namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.MultiplaMensal
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art.RepositorioNacional;
    using System.Collections.Generic;
    using System.Linq;

    public class ArtMultiplaMensalNacionalContrato
    {
        public ArtMultiplaMensalNacionalContrato(ContratanteArt contratanteArt)
        {
            datainicio = contratanteArt.ObraServicoArtMultiplaMensal.DataInicio.ConverterDataFormatoDDMMYYY();
            datatermino = contratanteArt.ObraServicoArtMultiplaMensal.PrevisaoTermino.ConverterDataFormatoDDMMYYY();
            if (contratanteArt.ObraServicoArtMultiplaMensal.ValorArtIndividual != null)
                valor = contratanteArt.ObraServicoArtMultiplaMensal.ValorArtIndividual.Value;

            quantidade = contratanteArt.QuantidadeAtividades.Sum(t => t.Quantidade);

            unidade = string.Join("/", contratanteArt.QuantidadeAtividades.Select(t => t.AtividadeTecnicaArt.UnidadeMedidaAtividadeArt.Descricao));
            acaoinstitucional = ObterAcaoInstitucional(contratanteArt.ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID ?? 0);
            identificacoes = ObterIdentificacoes(contratanteArt);
            enderecos = ObterEnderecos(contratanteArt);
        }

        public string datainicio { get; set; }
        public string datatermino { get; set; }
        public decimal valor { get; set; }
        public int acaoinstitucional { get; set; }
        public decimal quantidade { get; set; }
        public string unidade { get; set; }
        public ArtMultiplaMensalNacionalGerenciamento gerenciamento { get; set; }

        public List<ArtNacionalIdentificacao> identificacoes { get; set; }
        public List<ArtNacionalEndereco> enderecos { get; set; }

        public List<ArtNacionalIdentificacao> ObterIdentificacoes(ContratanteArt contratanteArt)
        {
            return new List<ArtNacionalIdentificacao> { new ArtNacionalIdentificacao(contratanteArt) };
        }

        public List<ArtNacionalEndereco> ObterEnderecos(ContratanteArt contratanteArt)
        {
            return new List<ArtNacionalEndereco> { new ArtNacionalEndereco(contratanteArt.EnderecoArt, 1) };
        }

        private int ObterAcaoInstitucional(ETipoAcaoInstitucional artTipoAcaoInstitucionalValorID)
        {
            switch (artTipoAcaoInstitucionalValorID)
            {
                case ETipoAcaoInstitucional.AGRICULTURA_FAMILIAR:
                    return (int)EAcaoInconstitucionalArtNacional.Agricultura_familiar;
                case ETipoAcaoInstitucional.CALAMIDADE_PÚBLICA:
                    return (int)EAcaoInconstitucionalArtNacional.Calamidade_Pública;
                case ETipoAcaoInstitucional.CONVÊNIO_DO_CREA:
                    return (int)EAcaoInconstitucionalArtNacional.Convênio_do_Crea;
                case ETipoAcaoInstitucional.ENTIDADE_BENEFICENTE:
                    return (int)EAcaoInconstitucionalArtNacional.Entidade_Beneficente;
                case ETipoAcaoInstitucional.MORADIA_POPULAR:
                    return (int)EAcaoInconstitucionalArtNacional.Moradia_Popular;
                case ETipoAcaoInstitucional.ORGÃO_PUBLICO:
                    return (int)EAcaoInconstitucionalArtNacional.Órgão_Público;
            }

            return 0;
        }
    }
}