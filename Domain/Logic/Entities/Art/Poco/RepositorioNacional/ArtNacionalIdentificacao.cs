namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using ConstantTypes;
    using ConstantTypes.Art.RepositorioNacional;

    public class ArtNacionalIdentificacao
    {
        public ArtNacionalIdentificacao(ContratanteArt contratanteArt)
        {
            tipo = (int)ETipoIdentificacaoArtNacional.Contratante;
            tipopessoa = ObterTipoPessoa(contratanteArt.TipoContratanteValorID);
            nome = contratanteArt.NomeContratante;
            documento = contratanteArt.CpfCnpjContratante;
            estrangeiro = contratanteArt.TipoContratanteValorID == ETipoContratante.PESSOA_JURÍDICA_ESTRANGEIRA || contratanteArt.TipoContratanteValorID == ETipoContratante.PESSOA_FÍSICA_ESTRANGEIRA;

            if (contratanteArt.EnderecoArt != null) endereco = new ArtNacionalEndereco(contratanteArt.EnderecoArt);
        }

        public ArtNacionalIdentificacao(ObraServicoArt obraServicoArt)
        {
            tipo = (int)ETipoIdentificacaoArtNacional.Proprietário;
            tipopessoa = ObterTipoPessoa(obraServicoArt.TipoProprietarioID);
            nome = obraServicoArt.NomeProprietario;
            documento = obraServicoArt.CpfCnpjProprietario;
            estrangeiro = obraServicoArt.TipoProprietarioID == ETipoContratante.PESSOA_JURÍDICA_ESTRANGEIRA || obraServicoArt.TipoProprietarioID == ETipoContratante.PESSOA_FÍSICA_ESTRANGEIRA;
        }

        public int tipo { get; set; }
        public int tipopessoa { get; set; }
        public string nome { get; set; }
        public string documento { get; set; }
        public string ddd { get; set; }
        public string telefone { get; set; }
        public string email { get; set; }
        public bool estrangeiro { get; set; }
        public ArtNacionalEndereco endereco { get; set; }

        public int ObterTipoPessoa(ETipoContratante tipoContratante)
        {
            switch (tipoContratante)
            {
                case ETipoContratante.PESSOA_FÍSICA:
                    return (int)ETipoPessoaArtNacional.Pessoa_física;
                case ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO:
                    return (int)ETipoPessoaArtNacional.Pessoa_Jurídica_de_Direito_Privado;
                case ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO:
                    return (int)ETipoPessoaArtNacional.Pessoa_Jurídica_de_Direito_Público;
                case ETipoContratante.PESSOA_FÍSICA_ESTRANGEIRA:
                    return (int)ETipoPessoaArtNacional.Pessoa_física;
                case ETipoContratante.PESSOA_JURÍDICA_ESTRANGEIRA:
                    return (int)ETipoPessoaArtNacional.Pessoa_Jurídica;
            }

            return 0;
        }
    }
}