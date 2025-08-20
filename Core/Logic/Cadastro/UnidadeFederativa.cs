namespace Core.Logic.Cadastro
{
    using System.Collections.Generic;

    public partial class UnidadeFederativa
    {
        public UnidadeFederativa()
        {
            this.Municipios = new List<Municipio>();
        }

        public int UnidadeFederativaID { get; set; }
        public string UF { get; set; }
        public virtual ICollection<Municipio> Municipios { get; set; }
    }
}
