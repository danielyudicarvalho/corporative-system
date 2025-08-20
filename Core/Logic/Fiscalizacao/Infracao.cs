using System;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Fiscalizacao
{
    public class Infracao
    {
        public int InfracaoID { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; } // fazer enum
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}