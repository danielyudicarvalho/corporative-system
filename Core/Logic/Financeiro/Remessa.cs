using System;
using System.Collections.Generic;
using Core.Logic.Autenticacao;
using Core.Logic.Cadastro;

namespace Core.Logic.Financeiro
{
    public class Remessa
    {
        public Remessa()
        {
            Boletos = new List<Boleto>();
        }

        public int RemessaID { get; set; }
        public string NumeroRemessa { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual Usuario Usuario { get; set; }
        public virtual ICollection<Boleto> Boletos { get; set; }

        //Não mapeado
        public Anexo Anexo { get; set; }
        public int Numero { get; set; }
        public DateTime? DataFim { get; set; }



    }
}
