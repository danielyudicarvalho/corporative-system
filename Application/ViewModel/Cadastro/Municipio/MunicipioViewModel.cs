namespace Application.ViewModel.Cadastro.Municipio
{
    public class MunicipioViewModel
    {
        public int MunicipioID { get; set; }
        public int UnidadeFederativaID { get; set; }
        public string Nome { get; set; }
        public int MunicipioIBGE { get; set; }
        public int? MunicipioIDGalera { get; set; }
        public string Descricao { get; protected set; }
    }
}