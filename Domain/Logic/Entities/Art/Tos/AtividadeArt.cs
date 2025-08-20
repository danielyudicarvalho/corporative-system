namespace Domain.Logic.Entities.Art.Tos
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using ConstantTypes.Art;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class AtividadeArt : BaseEntity
    {
        public int AtividadeArtID { get; set; }
        public string Descricao { get; set; }
        public int? GaleraCodigo { get; set; }
        public bool EhMultipla { get; set; }
        public int? CodigoCONFEA { get; set; }
        public string Ajuda { get; set; }
        public int? NovaAtividadeArtID { get; set; }
        public EGrupoAtividadeArt? GrupoAtividadeArtID { get; set; }
        public ESituacaoAtividadeArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual AtividadeArt NovaAtividadeArt { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<Valor> TiposArt { get; set; } = new List<Valor>();
        public virtual ICollection<AtividadeTecnicaArt> AtividadesTecnicasArt { get; set; } = new List<AtividadeTecnicaArt>();

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe a Descrição");

            return EhValido;
        }

        public bool PermiteAssociacaoAoCub()
        {
            if (TiposArt.All(x => x.ValorID != (int)ETipoArt.OBRA_SERVIÇO))
                AdicionarQuebraDeRegra("Atividae não pertênce ao Tipo de ART de Obra/Serviço");

            return EhValido;
        }

        public void VerificaSePossuiCodigoDoConfea()
        {
            if (CodigoCONFEA.HasValue) return;

            AdicionarQuebraDeRegra($"A atividade {Descricao} não pode mais ser utilizada pois não possui código do CONFEA!");

        }

        public override string ToString()
        {
            return Descricao;
        }

        internal bool PodeGerarSaldoRA()
        {
            return CodigoCONFEA == (int)EAtividadeArtCodigoConfea.Assistência;
        }
    }
}