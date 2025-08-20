namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Commons.Util;
    public class ArtNacionalEndereco
    {
        public ArtNacionalEndereco(EnderecoArt enderecoArt, int? tipo = null)
        {
            this.tipo = tipo;
            pais = enderecoArt.Pais.Sigla;
            cep = enderecoArt.Cep;
            logradouro = enderecoArt.Logradouro;
            numero = enderecoArt.Numero;
            complemento = enderecoArt.Complemento;
            bairro = enderecoArt.Bairro.RecortarTexto(100);
            cidade = ObterCidade(enderecoArt);
            uf = ObterUf(enderecoArt);

            //Pegar a primeira palavra
            tipologradouro = logradouro.Split(' ')[0];
        }

        public int? tipo { get; set; }
        public string pais { get; set; }
        public string cep { get; set; }
        public string tipologradouro { get; set; }
        public string logradouro { get; set; }
        public string numero { get; set; }
        public string complemento { get; set; }
        public string bairro { get; set; }
        public string cidade { get; set; }
        public string uf { get; set; }

        public string ObterCidade(EnderecoArt enderecoArt)
        {
            return enderecoArt.Municipio?.Nome ?? enderecoArt.Cidade;
        }

        public string ObterUf(EnderecoArt enderecoArt)
        {
            return enderecoArt.Municipio?.UnidadeFederativa?.UF ?? (enderecoArt.PaisID == EPais.Brasil.ToInt16() ? enderecoArt.Estado.RecortarTexto(2) : null);
        }
    }
}