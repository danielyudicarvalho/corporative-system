namespace Domain.Logic.Entities.Art.SincronizacaoMobile
{
    public class ArtEnderecoSincronizacaoMobile
    {
        public ArtEnderecoSincronizacaoMobile() { }

        public ArtEnderecoSincronizacaoMobile(EnderecoArt endereco)
        {
            EnderecoArtID = endereco.EnderecoArtID;
            Logradouro = endereco.Logradouro;
            Numero = endereco.Numero;
            Cep = endereco.Cep;
            Bairro = endereco.Bairro;
            MunicipioID = endereco.MunicipioID;
            MunicipioNome = endereco.Municipio?.Nome;
            Complemento = endereco.Complemento;
            Cidade = endereco.Cidade;
            Estado = endereco.Estado;
        }

        public int EnderecoArtID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Bairro { get; set; }
        public int? MunicipioID { get; set; }
        public string MunicipioNome { get; set; }
        public string Complemento { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
    }
}