namespace Domain.Logic.Entities.Art
{
    using System;
    using ConstantTypes;
    using Autenticacao;
    using Architecture;
    using System.Collections.Generic;

    public class ArtMotivoIndeferimentoSubstituicao : BaseEntity
    {
        public ArtMotivoIndeferimentoSubstituicao()
        {
            ArtSubstituicoes = new List<ArtSubstituicao>();
        }

        public int ArtMotivoIndeferimentoSubstituicaoID { get; set; }
        public string Descricao { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ArtSubstituicao> ArtSubstituicoes { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}