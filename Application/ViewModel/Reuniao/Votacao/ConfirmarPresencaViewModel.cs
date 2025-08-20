namespace Application.ViewModel.Reuniao.Votacao
{
    using Base;
    using System;
    using System.ComponentModel.DataAnnotations;
    public class ConfirmarPresencaViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public Guid CodigoParticipante { get; set; }

        [Required(ErrorMessage = "Informe a senha."), Display(Name = "Senha:"), StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        public string Senha { get; set; }
    }
}