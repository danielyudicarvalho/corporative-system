using System.ComponentModel.DataAnnotations;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class EnviarNovoComunicadoPorEmailViewModel
    {
        public int ComunicadoFiscalizacaoID { get; set; }
        public ComunicadoFiscalizacao Comunicado { get; set; }

        [Display(Name = "Email:"), Required(ErrorMessage = "Campo Obrigatório!")]
        [EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!")]
        public string Email { get; set; }        
    }
}