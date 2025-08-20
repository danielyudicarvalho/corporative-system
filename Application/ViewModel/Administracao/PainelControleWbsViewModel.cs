namespace Application.ViewModel.Administracao
{
    public class PainelControleWbsViewModel
    {
        public int PainelControleWbsID { get; set; }
        public string DescricaoServico { get; set; }
        public string Url { get; set; }
        public bool ECrea { get; set; }

        public string ObterUrl(string enderecoWbs)
        {
            var baseUrl = !ECrea ? string.Empty : enderecoWbs;
            return $"{baseUrl}{Url}";
        }
    }
}