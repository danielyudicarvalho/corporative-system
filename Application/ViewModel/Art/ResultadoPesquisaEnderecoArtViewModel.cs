namespace Application.ViewModel.Art
{
    using Domain.Logic.ConstantTypes.Cadastro;

    public class ResultadoPesquisaEnderecoArtViewModel
    {
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Bairro { get; set; }
        public EPais? PaisID { get; set; }
        public string Complemento { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string CoordenadaGeografica { get; set; }
    }
}