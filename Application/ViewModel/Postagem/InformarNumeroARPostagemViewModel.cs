namespace Application.ViewModel.Postagem
{
    using Base;
    using Cadastro.Componentes.Endereco;
    using System.ComponentModel.DataAnnotations;

    public class InformarNumeroARPostagemViewModel : BaseViewModel
    {
        public int ControlePostagemID { get; set; }
        public string Nome { get; set; }
        public int? AutoInfracaoID { get; set; }

        [Display(Name = "Número AR:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroAR { get; set; }

        [Display(Name = "Mão Própria?")]
        public bool MaoPropria { get; set; }

        public EnderecoViewModel Endereco { get; set; }
    }
}