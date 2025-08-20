namespace Domain.Logic.Entities.Art.Tos
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using System;
    using System.Collections.Generic;

    public class GrupoArt : Auditor
    {
        public int GrupoArtID { get; set; }
        public string Descricao { get; set; }
        public int? GrupoArtPaiID { get; set; }
        public int? CONFEAID { get; set; }
        public string CodigoCONFEA { get; set; }
        public ESituacaoGrupoArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroDecisao { get; set; }
        public EAreaInstancia? AreaID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual GrupoArt GrupoArtPai { get; set; }
        
        public virtual ICollection<GrupoArt> GrupoArtFilhas { get; set; } = new List<GrupoArt>();
        public virtual ICollection<TipoObraServicoArt> ItensObraServico {get;set;} = new List<TipoObraServicoArt>();

        public string ObterDescricaoCompleta()
        {
            return GrupoArtPaiID.HasValue ? $"{GrupoArtPai?.Descricao} => {Descricao}" : Descricao;
        }
    }
}