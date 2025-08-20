namespace Application.ViewModel.Cadastro.Pergunta
{
    using Resposta;
    using System.ComponentModel.DataAnnotations;

    public class PerguntaViewModel
    {
        public int PerguntaID { get; set; }

        [Display(Name = "Descriçao:"), Required(ErrorMessage = "Informe a Descrição!"), StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        public string Descricao { get; set; }

        [Display(Name = "A pergunta é obrigatória?")]
        public bool EhObrigatoria { get; set; }

        [Display(Name = "A pergunta é de multipla escolha?")]
        public bool EhMultiplaEscolha { get; set; }

        private RespostaViewModel respostaViewModel;
        public RespostaViewModel RespostaViewModel
        {
            get { return respostaViewModel ?? (respostaViewModel = new RespostaViewModel()); }
            set { respostaViewModel = value; }
        }
    }
}