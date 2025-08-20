namespace Domain.Logic.Entities.Cadastro
{
    using Art;
    using Art.Tos;
    using Domain.Logic.Entities.Administracao;
    using System.Collections.Generic;
    public class Valor
    {
        public Valor() { }

        public Valor(int valorID, string descricao, int tipoID)
        {
            ValorID = valorID;
            Descricao = descricao;
            TipoID = tipoID;
        }

        public int ValorID { get; set; }
        public int TipoID { get; set; }
        public string Descricao { get; set; }
        public int? Ordem { get; set; }

        public virtual Tipo Tipo { get; set; }

        public virtual ICollection<AtividadeArt> AtividadesArt { get; set; } = new List<AtividadeArt>();
        public virtual ICollection<UnidadeAtividadeArt> UnidadesArt { get; set; } = new List<UnidadeAtividadeArt>();
        public virtual ICollection<Area> AreasModalidadesCurso { get; set; } = new List<Area>();

        public override string ToString()
        {
            return Descricao;
        }
    }
}