using Core.Architecture;
using Core.Logic.ConstantTypes;
using System;
using System.Collections.Generic;

namespace Core.Logic.Receituario
{
    public class ClasseToxicologica : Auditor
    {
        public ClasseToxicologica()
        {
            ProdutosComercias = new HashSet<ProdutoComercial>();
        }

        public int CodigoClasseToxicologicaIagroID { get; set; }        
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ICollection<ProdutoComercial> ProdutosComercias { get; set; }
    }
}
