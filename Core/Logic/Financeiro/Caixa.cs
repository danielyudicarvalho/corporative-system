using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Financeiro
{
    public class Caixa
    {
        public int CaixaID { get; set; }

        public int? ContaBancariaID { get; set; }
        public virtual ContaBancaria ContaBancaria { get; set; }

        public string Descricao { get; set; }

        public bool GeraBoleto { get; set; }

        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
    }
}
