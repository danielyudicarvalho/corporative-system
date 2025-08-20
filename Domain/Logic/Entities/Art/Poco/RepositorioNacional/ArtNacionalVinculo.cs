namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using System.Linq;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Art.RepositorioNacional;
    public class ArtNacionalVinculo
    {
        public ArtNacionalVinculo(EVinculoArtNacional tipoVinculo, string numero)
        {
            tipo = tipoVinculo.Descricao();
            art = numero;
        }

        public ArtNacionalVinculo(Art artVinculada)
        {
            tipo = ObterTipoVinculo(artVinculada.TipoVinculoParticipacaoTecnicaValorID, artVinculada.TipoParticipacaoTecnicaValorID);
            art = artVinculada.Numero;
        }

        public ArtNacionalVinculo(Art artObraServico, string numero)
        {
            tipo = ObterTipoVinculo(artObraServico.TipoVinculoParticipacaoTecnicaValorID,artObraServico.TipoParticipacaoTecnicaValorID);
            art = numero;
        }

        public string tipo { get; set; }
        public string art { get; set; }

        private string ObterTipoVinculo(ETipoVinculoParticipacaoTecnica? artTipoVinculoParticipacaoTecnicaValorID, ETipoParticipacaoTecnica? tipoParticipacaoTecnicaValorID)
        {
            if (ETipoVinculoParticipacaoTecnica.REGISTRO_DE_ATIVIDADES_DIFERENCIADAS_PARA_UMA_MESMA_EMPRESA == artTipoVinculoParticipacaoTecnicaValorID)
                return EVinculoArtNacional.Vícnulo_por_Forma_de_Registro.Descricao();

            if (ETipoVinculoParticipacaoTecnica.Alteração_Contratual == artTipoVinculoParticipacaoTecnicaValorID)
                return EVinculoArtNacional.Vícnulo_por_Contrato.Descricao();

            if (artTipoVinculoParticipacaoTecnicaValorID.HasValue && new[]
            {
                ETipoVinculoParticipacaoTecnica.TROCA_DE_RESPONSÁBILIDADE_TÉCNICA,
                ETipoVinculoParticipacaoTecnica.SUBEMPREITADA,
                ETipoVinculoParticipacaoTecnica.VÍNCULO_DE_ART_DE_OUTRO_ESTADO,
                ETipoVinculoParticipacaoTecnica.OUTROS
            }.Contains(artTipoVinculoParticipacaoTecnicaValorID.Value))
                return EVinculoArtNacional.Vícnulo_por_Participação_Técnica.Descricao();

            if (tipoParticipacaoTecnicaValorID.HasValue)
            {
                switch (tipoParticipacaoTecnicaValorID.Value)
                {
                    case ETipoParticipacaoTecnica.INDIVIDUAL:
                        return EVinculoArtNacional.Vícnulo_por_Forma_de_Registro.Descricao();
                    case ETipoParticipacaoTecnica.COAUTOR:
                    case ETipoParticipacaoTecnica.COAUTORIA_VINCULADA:
                    case ETipoParticipacaoTecnica.CORRESPONSABILIDADE:
                    case ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA:
                    case ETipoParticipacaoTecnica.EQUIPE:
                    case ETipoParticipacaoTecnica.EQUIPE_VINCULADA:
                        return EVinculoArtNacional.Vícnulo_por_Participação_Técnica.Descricao();
                        
                }
            }

            return string.Empty;
        }
    }
}