using System;

namespace Domain.Architecture
{
    [Serializable]
    public class Paginacao
    {
        public int QtdItens { get; set; }
        public int PaginaAtual { get; set; }
        public int QtdPaginas { set; get; } 
    }
}