namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Art;
    using System;

    public class NivelOperacaoArt : BaseEntity
    {
        public int NivelOperacaoArtID { get; set; }
        public string Descricao { get; set; }
        public int? GaleraCodigo { get; set; }
        public int? CodigoCONFEA { get; set; }
        public ESituacaoNivelOperacaoArt SituacaoValorID { get; set; }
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

        public override string ToString()
        {
            return Descricao;
        }

        public void VerificaSePossuiCodigoDoConfea()
        {
            if (CodigoCONFEA.HasValue) return;

            AdicionarQuebraDeRegra($"O nível {Descricao} não pode mais ser utilizada pois não possui código do CONFEA!");

        }

        internal bool PodeGerarSaldoRA()
        {
            return CodigoCONFEA == (int)ENivelOperacaoArtCodigoConfea.Assistência;
        }
    }
}