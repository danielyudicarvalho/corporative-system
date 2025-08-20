namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;

    public class FinalidadeArt : BaseEntity
    {
        public int FinalidadeArtID { get; set; }
        public int CodigoCONFEA { get; set; }
        public string Descricao { get; set; }
        public ESituacaoFinalidadeArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            return EhValido;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoFinalidadeArt situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A finalidade não está {situacao.Descricao()}!");
        }

        public override string ToString()
        {
            return Descricao;
        }
    }
}