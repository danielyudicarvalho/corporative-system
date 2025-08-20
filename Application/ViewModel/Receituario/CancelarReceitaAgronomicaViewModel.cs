using Application.ViewModel.Receituario.Manutencao;

namespace Application.ViewModel.Receituario
{
    using System.ComponentModel.DataAnnotations;

    public class CancelarReceitaAgronomicaViewModel : PesquisaReceitaAgronomicaViewModel
    {
        public int ReceitaAgronomicaID { get; set; }

        [Display(Name = "Motivo:"), StringLength(1000, ErrorMessage = "Máximo 1.000 caracteres!"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string MotivoCancelamento { get; set; }
    }
}