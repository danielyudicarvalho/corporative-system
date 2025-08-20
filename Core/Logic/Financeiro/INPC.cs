using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Financeiro
{
    public class INPC
    {
        public int INPCID { get; set; }
        public int MesReferencia { get; set; }
        public int AnoReferencia { get; set; }
        public decimal Porcentagem { get; set; }
        public ESituacaoINPC SituacaoValorID { get; set; }

        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}