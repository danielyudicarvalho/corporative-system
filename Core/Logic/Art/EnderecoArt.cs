namespace Core.Logic.Art
{
    using Cadastro;
    using System.Collections.Generic;

    public class EnderecoArt
    {
        public EnderecoArt()
        {
            ObrasServicos = new HashSet<ObraServicoArt>();
        }

        public int EnderecoArtID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Bairro { get; set; }
        public int? MunicipioID { get; set; }
        public int PaisID { get; set; }
        public string Complemento { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public int? CoordenadaGeograficaID { get; set; }

        public virtual Municipio Municipio { get; set; }
        public virtual Pais Pais { get; set; }
        public virtual CoordenadaGeografica CoordenadaGeografica { get; set; }

        public virtual ICollection<ContratanteArt> Contratantes { get; set; }
        public virtual ICollection<VinculoContratual> VinculosContratuais { get; set; }
        public virtual ICollection<ObraServicoArt> ObrasServicos { get; set; }


        public override string ToString()
        {
            return Logradouro + ", " + Numero + " " + Bairro +" "+ Municipio?.Nome + " - " +
                   Municipio?.UnidadeFederativa?.UF;
        }
    }
}
