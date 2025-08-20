namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using ConstantTypes.Art.RepositorioNacional;
    using System.Collections.Generic;
    public abstract class ArtNacional
    {
        protected ArtNacional(Art art)
        {
            numero = art.Numero;
            formaregistro = ObterFormaRegistro(art);
            tiporegistro = ObterTipoRegistro(art);
            dataregistro = art.ObterDataRegistro().ConverterDataFormatoDDMMYYY();
            observacoes = art.Observacao;
            responsavel = new ArtNacionalResponsavel(art);
            financeiro = new ArtNacionalFinanceiro(art);

            if (art.EntidadeClasse != null)
                entidadeclasse = new ArtNacionalEntidadeClasse(art);

            if (art.SituacaoValorID != ESituacaoART.ATIVA)
                gerenciamento = new ArtNacionalGerenciamento(art);

            if(art.EhSubstituicao)
                AdicionarVinculo(new ArtNacionalVinculo(EVinculoArtNacional.Vícnulo_por_Forma_de_Registro,art.ObterNumeroArtSubstituida()));

            PreencherDeclaracao(art);
            PreencherHistorico(art);
        }

        public int codcrea => (int)EConselhoRegional.CREA___MS;
        public string numero { get; set; }
        public int tiporegistro { get; set; }
        public int formaregistro { get; set; }
        public int situacao => 3; // Situação de envio sempre registrada;
        public string dataregistro { get; set; }
        public string observacoes { get; set; }
        public ArtNacionalResponsavel responsavel { get; set; }
        public ArtNacionalFinanceiro financeiro { get; set; }
        public ArtNacionalEntidadeClasse entidadeclasse { get; set; }
        public ArtNacionalGerenciamento gerenciamento { get; set; }
        public List<ArtNacionalHistorico> historicos { get; set; }
        public List<ArtNacionalDeclaracao> declaracoes { get; set; }
        public List<ArtNacionalVinculo> vinculos { get; set; }

        private int ObterFormaRegistro(Art art)
        {
            if (art.EhSubstituicao && !art.ArtComplementarID.HasValue)
                return (int)EFormaRegistroArtNacional.Substituição;

            if (art.ArtComplementarID.HasValue)
                return (int)EFormaRegistroArtNacional.Complementar;

            return (int)EFormaRegistroArtNacional.Inicial;
        }

        private int ObterTipoRegistro(Art art)
        {
            switch (art.TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    return (int)ETipoRegistroArtNacional.Obra_Serviço;
                case ETipoArt.MULTIPLA_MENSAL:
                    return (int)ETipoRegistroArtNacional.Múltipla_Mensal;
                case ETipoArt.CARGO__FUNÇÃO:
                    return (int)ETipoRegistroArtNacional.Cargo__Função;
            }

            return 0;
        }
        protected void AdicionarVinculo(ArtNacionalVinculo vinculo)
        {
            if (vinculos == null)
                vinculos = new List<ArtNacionalVinculo>();

            vinculos.Add(vinculo);
        }

        private void PreencherDeclaracao(Art art)
        {
            if (!(art.Decreto5296 ?? false) && !(art.Lei9307 ?? false)) return;

            declaracoes = new List<ArtNacionalDeclaracao>();
            if (art.Decreto5296 ?? false)
                declaracoes.Add(new ArtNacionalDeclaracao(EDeclaracaoArtNacional.Acessibilidade));

            if (art.Lei9307 ?? false)
                declaracoes.Add(new ArtNacionalDeclaracao(EDeclaracaoArtNacional.Arbitragem));
        }

        private void PreencherHistorico(Art art)
        {
            historicos = new List<ArtNacionalHistorico>
            {
                new ArtNacionalHistorico(ESituacaoArtNacional.Art_Preenchida, art.DataCadastro),
                new ArtNacionalHistorico(ESituacaoArtNacional.Art_Cadastrada, art.DataConclusao.Value),
                new ArtNacionalHistorico(ESituacaoArtNacional.Art_Registrada, art.ObterDataRegistro())
            };
        }
    }
}