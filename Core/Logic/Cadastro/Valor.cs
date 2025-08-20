namespace Core.Logic.Cadastro
{
    using System.Collections.Generic;
    using Art;

    public class Valor
    {
        public Valor()
        {
            AtividadesArt = new List<AtividadeArt>();
            UnidadesArt = new List<UnidadeAtividadeArt>();
            AreasModalidadesCurso = new List<AreaModalidadeCurso>();
        }

        public int ValorID { get; set; }
        public int TipoID { get; set; }
        public string Descricao { get; set; }
        public int? Ordem { get; set; }
        public virtual Tipo Tipo { get; set; }

       
        public virtual ICollection<AtividadeArt> AtividadesArt { get; set; }
        public virtual ICollection<UnidadeAtividadeArt> UnidadesArt { get; set; }
        public virtual ICollection<AreaModalidadeCurso> AreasModalidadesCurso { get; set; }
    }
}
