namespace Application.ViewModel.Autenticacao.Usuario
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    public class AlterarFotoViewModel : BaseViewModel
    {        
        public string VoltarActionOrigem { get; set; }
        public string VoltarControllerOrigem { get; set; }

        public NovoAnexoViewModel Anexo { get; set; }
    }
}