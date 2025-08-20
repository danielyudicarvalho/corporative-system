namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;

    public class UnidadeAtividadeArtHistorico : BaseEntity
    {
        public int UnidadeAtividadeArtHistoricoID { get; set; }
        public int UnidadeAtividadeArtID { get; set; }
        public int? NovaUnidadeAtividadeArtID { get; set; }
        public ESituacaoUnidadeAtividadeArt? SituacaoValorID { get; set; }
        public int UsuarioID { get; set; }
        public DateTime Data { get; set; }

        public virtual UnidadeAtividadeArt UnidadeAtividadeArt { get; set; }
        public virtual UnidadeAtividadeArt NovaUnidadeAtividadeArt { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            return EhValido;
        }
    }
}