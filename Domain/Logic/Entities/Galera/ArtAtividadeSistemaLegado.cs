namespace Domain.Logic.Entities.Galera
{
    using Newtonsoft.Json;
    public class ArtAtividadeSistemaLegado
    {
        public long AtividadeArtID { get; set; }
        public long ArtID { get; set; }
        public int Nivel { get; set; }
        public int Atividade { get; set; }
        public string Codigo { get; set; }
        public decimal? Quantidade { get; set; }
        public int Unidade { get; set; }
        public string GapAtividade2 { get; set; }
        public string GapNumeroArt { get; set; }

        [JsonIgnore]
        public virtual ArtSistemaLegado Art { get; set; }
        [JsonIgnore]
        public virtual AtividadeArtSistemaLegado AtividadeArt { get; set; }
        [JsonIgnore]
        public virtual ClassificacaoArtSistemaLegado Classificacao { get; set; }
        [JsonIgnore]
        public virtual ClassificacaoArtWebSistemaLegado ClassificacaoArtWeb { get; set; }
        [JsonIgnore]
        public virtual NivelArtSistemaLegado NivelArt { get; set; }
        [JsonIgnore]
        public virtual UnidadeMedidaArtSistemaLegado UnidadeMedida { get; set; }

        internal void Alterar(ArtAtividadeSistemaLegado atividadeTela)
        {
            Nivel = atividadeTela.Nivel;
            Atividade = atividadeTela.Atividade;
            Codigo = atividadeTela.Codigo;
            Quantidade = atividadeTela.Quantidade;
            Unidade = atividadeTela.Unidade;
            GapAtividade2 = atividadeTela.GapAtividade2;
            GapNumeroArt = atividadeTela.GapNumeroArt;
        }

        public string ObterClassificacao()
        {
            return ClassificacaoArtWeb?.Descricao ?? Classificacao?.Descricao;
        }

        public override string ToString()
        {
            return $"{Atividade} - {AtividadeArt?.Descricao} | {Codigo} - {ObterClassificacao()} | {Nivel} - {NivelArt?.Nivel} | {Quantidade:N4} | {Unidade} - {UnidadeMedida?.Descricao}";
        }
    }
}