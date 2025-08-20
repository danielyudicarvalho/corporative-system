namespace Domain.Logic.Entities.Cadastro
{
    using System.Collections.Generic;

    public class Tipo
    {
        public int TipoID { get; set; }
        public string Descricao { get; set; }

        public virtual ICollection<Valor> Valores { get; set; } = new List<Valor>();
    }
}