using System;
using System.Collections.Generic;

namespace Domain.Logic.Entities.Poco.ESaniagro.Produtos
{
    [Serializable]
    public class RetornoProdutos : BaseRetorno
    {
        public List<Produtos> Produtos { get; set; }
    }    
}