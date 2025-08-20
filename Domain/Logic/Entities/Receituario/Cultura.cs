
using System;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Receituario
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
