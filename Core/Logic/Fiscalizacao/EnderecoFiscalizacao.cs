namespace Core.Logic.Fiscalizacao
{
    using Art;
    using Logic.Cadastro;

    public class EnderecoFiscalizacao
    {
        public EnderecoFiscalizacao() { }

        public EnderecoFiscalizacao(EnderecoArt endereco)
        {
            Cep = endereco.Cep;
            Complemento = endereco.Complemento;
            Numero = endereco.Numero;
            Bairro = endereco.Bairro;
            Logradouro = endereco.Logradouro;
            MunicipioID = endereco.MunicipioID;
        }

        public int EnderecoFiscalizacaoID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Bairro { get; set; }
        public int? MunicipioID { get; set; }
        public string Complemento { get; set; }
        public int? CoordenadaGeograficaID { get; set; }
        public string CaixaPostal { get; set; }

        public virtual Municipio Municipio { get; set; }
        public virtual CoordenadaGeografica CoordenadaGeografica { get; set; }

        public EnderecoFiscalizacao Clone()
        {
            return new EnderecoFiscalizacao
            {
                Logradouro = Logradouro,
                Numero = Numero,
                Cep = Cep,
                Bairro = Bairro,
                MunicipioID = MunicipioID,
                CoordenadaGeografica = CoordenadaGeograficaID.HasValue ? CoordenadaGeografica.Clone() : null
            };
        }

        public override string ToString()
        {
            return Logradouro + ", " + Numero + " " + Bairro+ " " + Municipio?.Nome + " - " + Municipio?.UnidadeFederativa?.UF;
        }
    }
}