namespace Application.ViewModel.Reuniao.Votacao
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AdicionarOpcaoVotacaoViewModel
    {
        public Guid Codigo { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(200, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres!")]
        public string Descricao { get; set; }
    }
}