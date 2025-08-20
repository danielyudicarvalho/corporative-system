using System;
using System.Collections.Generic;

namespace Core.Logic.Poco.ESaniagro.Produtos
{
    [Serializable]
    public class RetornoProdutos : BaseRetorno
    {
        public List<Produtos> Produtos { get; set; }
    }    
}