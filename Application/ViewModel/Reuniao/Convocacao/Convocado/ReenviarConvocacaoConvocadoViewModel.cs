namespace Application.ViewModel.Reuniao.Convocacao.Convocado
{
    using Base;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ReenviarConvocacaoConvocadoViewModel : BaseViewModel
    {
        public int ReuniaoConvocacaoID { get; set; }
        public Guid Id { get; set; }
        public string EmailUsuario { get; set; }

        [Display(Name = "Texto:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Texto { get; set; }

        [Display(Name = "Convocado:")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string Email { get; set; }
    }
}