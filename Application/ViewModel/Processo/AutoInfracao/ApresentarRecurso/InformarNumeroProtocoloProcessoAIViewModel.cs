namespace Application.ViewModel.Processo.AutoInfracao.ApresentarRecurso
{
    using System.ComponentModel.DataAnnotations;
    using Base;

    public class InformarNumeroProtocoloProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }

        [Display(Name = "Verificação de segurança:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CpfCnpj { get; set; }

        public ApresentarRecursoProcessoAIViewModel ProcessoAutoInfracao { get; set; }
    }
}