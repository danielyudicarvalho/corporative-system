namespace Core.Logic.Cadastro
{
    using System.Collections.Generic;

    public partial class Tipo
    {
        public Tipo()
        {
            this.Valores = new List<Valor>();
        }

        public int TipoID { get; set; }
        public string Descricao { get; set; }
        public virtual ICollection<Valor> Valores { get; set; }
    }
}