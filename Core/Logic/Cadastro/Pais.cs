using System.Collections.Generic;

namespace Core.Logic.Cadastro
{
    public class Pais
    {
        public Pais()
        {
           // PessoasFisicas = new List<PessoaFisica>();
        }


        public int PaisID { get; set; }
        public string Nome { get; set; }
        public string SiglaAnterior { get; set; }
        public string Sigla { get; set; }
        public int CodigoISO { get; set; }

        //public virtual ICollection<PessoaFisica> PessoasFisicas { get;set;} 
    }
}
