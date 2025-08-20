namespace Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    public class TipoAfastamentoColaborador 
    {
        public  int TipoAfastamentoColaboradorID { get; set; }
        public string Descricao { get; set; }
        public int? QuantidadeDeDias { get; set; }
        public int? LimiteDeDias { get; set; }
        public ESituacaoTipoAfastamento SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override string ToString()
        {
            return Descricao;
        }

    }
}
