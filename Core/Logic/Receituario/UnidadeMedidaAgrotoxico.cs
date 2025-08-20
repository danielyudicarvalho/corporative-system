using Core.Architecture;
using Core.Logic.ConstantTypes;
using System;
using System.Collections.Generic;

namespace Core.Logic.Receituario 
{
    public class UnidadeMedidaAgrotoxico : Auditor
    {
        public UnidadeMedidaAgrotoxico()
        {
            ProdutosComerciais = new List<ProdutoComercial>();
        }

        public int CodigoUnidadeMedidaIagroID { get; set; }        
        public string Nome { get; set; }        
        public string Sigla { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool EhQuantidadeTotal { get; set; }

        public virtual ICollection<ProdutoComercial>  ProdutosComerciais { get; set; }
    }
}
