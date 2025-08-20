using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Pergunta.Resposta
{
    public class RespostaViewModel
    {
        public int PerguntaID { get; set; }

        public int RespostaID { get; set; }

        [Display(Name = "Descriçao:")]
        [Required(ErrorMessage = "Informe a Descrição!")]
        [StringLength(200, ErrorMessage = "Máximo 500 caracteres!")]
        public string Descricao { get; set; }

        [Display(Name = "A resposta é de discursiva?")]
        public bool EhDiscursiva { get; set; }

        public IEnumerable<Domain.Logic.Entities.Cadastro.Resposta> Respostas { get; set; }
    }
}
