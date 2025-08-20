
using System.Collections.Generic;

namespace Core.Logic.Autenticacao
{
    public class Modulo
    {
        public int ModuloID { get; set; }
        public string Descricao { get; set; }

        public virtual ICollection<Metodo> Metodos { get; set; }
    }
}
