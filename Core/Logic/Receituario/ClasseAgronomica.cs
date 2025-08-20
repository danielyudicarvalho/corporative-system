using Core.Architecture;
using Core.Logic.ConstantTypes;
using System;
using System.Collections.Generic;

namespace Core.Logic.Receituario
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
