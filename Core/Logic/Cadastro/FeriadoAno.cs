using Core.Logic.ConstantTypes;

namespace Core.Logic.Cadastro
{
    public partial class FeriadoAno
    {
        public int FeriadoID { get; set; }
        public int Ano { get; set; }
        public int? Dia { get; set; }
        public EMes? Mes { get; set; }

        public virtual Feriado Feriado { get; set; }
       
    }
}
