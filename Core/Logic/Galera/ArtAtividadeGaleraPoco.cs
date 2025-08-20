using System;

namespace Core.Logic.Galera
{
    public class ArtAtividadeGaleraPoco
    {
        public long Codigo { get; set; } // codigo
        public long CodigoArt { get; set; } // codart 
        public int ObjetoCodigo { get; set; } // objeto -- > AtividadeArt no eCrea
        public int NivelCodigo { get; set; } // nivel
        public string ClassificacaoCodigo { get; set; } // classificacao - exemplo 'A0105'
        public decimal Quantidade { get; set; } // qtde
        public int UnidadeCodigo { get; set; } // unidade
    }
}
