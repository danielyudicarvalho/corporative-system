namespace Application.ViewModel.Relatorios
{
    public class ImpressaoViewModel
    {
        public ImpressaoViewModel(string endercoAplicacao, string url)
        {
            Url = $"{endercoAplicacao}{url}";
            Type = "application/pdf";
        }

        public ImpressaoViewModel(string endercoAplicacao, string url, string type)
        {
            Url = url;
            Type = type;
        }
        public string Url { get; }
        public string Type { get; }
    }
}
