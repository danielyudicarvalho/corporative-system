namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    public class ProfissionalEnderecoParaEmissaoDeReceitaViewModel
    {
        public int TipoEnderecoID { get; set; }
        public string Tipo { get; set; }
        public string Cep { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Bairro { get; set; }
        public string Municipio { get; set; }
        public int MunicipioIBGE { get; set; }
    }
}
