namespace Application.ViewModel.GestaoDocumento.Passo.PalavraChave
{
    using Base;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AdicionarPalavraChaveGeDocViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int GeDocPalavraChaveID { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(50, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres!")]
        public string Descricao { get; set; }
    }
}