using System;
using System.Collections.Generic;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Receituario
{
    public class ClasseAgronomica : Auditor
    {
        public ClasseAgronomica()
        {
            Agrotoxicos = new HashSet<ProdutoComercial>();
        }

        public int CodigoClasseIagroID { get; set; }        
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; } 
        
        public virtual ICollection<ProdutoComercial> Agrotoxicos { get; set; }

    }
}
