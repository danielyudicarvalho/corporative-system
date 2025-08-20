using System.Collections.Generic;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Administracao
{
    public class Cargo
    {
        public Cargo()
        {
            PessoasAreas = new List<PessoaArea>();
            Areas = new List<Area>();
            
        }

        public int CargoID { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        
        public virtual ICollection<PessoaArea> PessoasAreas { get; set; }
        public virtual ICollection<Area> Areas { get; set; }

        
    }
}
