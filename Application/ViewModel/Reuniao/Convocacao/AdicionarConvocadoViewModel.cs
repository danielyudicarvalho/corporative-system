namespace Application.ViewModel.Reuniao.Convocacao
{
    using Base;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AdicionarConvocadoViewModel : BaseViewModel
    {
        public AdicionarConvocadoViewModel()
        {
            if (Codigo == Guid.Empty) Codigo = Guid.NewGuid();
        }

        public int ReuniaoConvocacaoID { get; set; }
        public int? PessoaFisicaID { get; set; }
        public Guid Codigo { get; set; }

        [Display(Name = "Nome:"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string Email { get; set; }

        [Display(Name = "Descrição:"), StringLength(250, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string Descricao { get; set; }
    }
}