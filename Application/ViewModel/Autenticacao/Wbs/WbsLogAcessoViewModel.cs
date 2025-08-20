namespace Application.ViewModel.Autenticacao.Wbs
{
    using Base;
    public class WbsLogAcessoViewModel : BaseViewModel
    {

        public WbsLogAcessoViewModel() { }

        public WbsLogAcessoViewModel(string chaveAcesso, string url, string ip, string parametro)
        {
            ChaveAcesso = chaveAcesso;
            Url = url;
            Ip = ip;
            Parametro = parametro;
        }

        public string ChaveAcesso { get; set; }
        public string Url { get; set; }
        public string Ip { get; set; }
        public string Parametro { get; set; }
    }
}
