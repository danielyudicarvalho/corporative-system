using Core.Architecture;
using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Receituario
{
    public class Cultura : Auditor
    {
        public int CodigoCulturaIagroID { get; set; }        
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}
