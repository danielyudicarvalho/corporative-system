namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class UnidadeAtividadeArt : BaseEntity
    {
        public int UnidadeAtividadeArtID { get; set; }
        public string Descricao { get; set; }
        public int? GaleraCodigo { get; set; }
        public int? CodigoCONFEA { get; set; }
        public string Sigla { get; set; }
        public int? NovaUnidadeAtividadeArtID { get; set; }
        public ESituacaoUnidadeAtividadeArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual UnidadeAtividadeArt NovaUnidadeAtividadeArt { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<Valor> TiposArt { get; set; } = new List<Valor>();
        public virtual ICollection<UnidadeAtividadeArtHistorico> Historicos { get; set; } = new List<UnidadeAtividadeArtHistorico>();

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

            AdicionarQuebraDeRegra($"A unidade {Descricao} não pode mais ser utilizada pois não possui código do CONFEA!");

        }
    }
}