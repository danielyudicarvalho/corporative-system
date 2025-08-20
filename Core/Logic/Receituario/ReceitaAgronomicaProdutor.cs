using System;
using Core.Logic.Cadastro;

namespace Core.Logic.Receituario
{
    [Serializable]
    public class ReceitaAgronomicaProdutor
    {
        public int ReceitaAgronomicaID { get; set; }
        public string Nome { get; set; }
        public string Propriedade { get; set; }
        public string CpfCnpj { get; set; }       
        public string Localizacao { get; set; }
        public int MunicipioID { get; set; }
        public string InscricaoEstadual { get; set; }

        public virtual ReceitaAgronomica ReceitaAgronomica { get; set; }
        public virtual Municipio Municipio { get; set; }
    }
}
