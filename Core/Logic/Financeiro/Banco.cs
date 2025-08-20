using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Financeiro
{
    public class Banco
    {
        public int BancoID { get; set; }
        public string Codigo { get; set; }
        public string Nome { get; set; }

        public ESituacao SituacaoValorID { get; set; }        
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
    }
}
