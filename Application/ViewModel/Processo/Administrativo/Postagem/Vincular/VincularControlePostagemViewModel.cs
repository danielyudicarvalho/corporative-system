namespace Application.ViewModel.Processo.Administrativo.Postagem.Vincular
{
    using Base;
    using Cadastro.Componentes.Endereco;
    using System.ComponentModel.DataAnnotations;

    public class VincularControlePostagemViewModel : BaseViewModel
    {
        public int ProcessoAdmInteressadoID { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        public EnderecoViewModel Endereco { get; set; }
    }
}