using System;
using System.Collections.Generic;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Cadastro
{
    public partial class Feriado
    {
        public Feriado()
        {
            this.FeriadosAno = new List<FeriadoAno>();
        }

        public int FeriadoID { get; set; }
        public EFeriado TipoFeriadoValorID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int? Dia { get; set; }
        public EMes? Mes { get; set; }
        public DateTime DataCadastro { get; set; }
        public string Nome { get; set; }
        public string Observacao { get; set; }
       
        public virtual ICollection<FeriadoAno> FeriadosAno { get; set; }
    }
}
