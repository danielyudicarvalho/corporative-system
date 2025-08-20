using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class ConsultaComunicadoFiscalizacaoViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CpfCnpjResponsavel { get; set; }

        public ComunicadoFiscalizacao Comunicado { get; set; }
    }
}