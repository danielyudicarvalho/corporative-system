namespace Domain.Logic.Entities.Cadastro
{
    using System.Collections.Generic;
    using ConstantTypes;

    public class UnidadeFederativa
    {
        public UnidadeFederativa()
        {
            Municipios = new List<Municipio>();
        }

        public int UnidadeFederativaID { get; set; }
        public string UF { get; set; }

        public string Nome { get; set; }

        public string Regiao { get; set; }

        public EConselhoRegional ConselhoRegionalID { get; set; }

        public virtual ICollection<Municipio> Municipios { get; set; }
    }
}
