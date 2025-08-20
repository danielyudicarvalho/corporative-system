using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Atendimento.Solicitacao.PJ;
using Domain.Logic.ConstantTypes.Atendimento;

namespace Application.ViewModel.Atendimento.Certidao.PJ
{
    public class NovaCertidaoPJViewModel : SolicitantePJViewModel
    {
        public bool EhEmpresa { get; set; }

        [Display(Name = "Tipo da Certidão:"), Required(ErrorMessage = "Informe o Tipo da Certidão!")]
        public ETipoCertidaoPJConsulta? TipoCertidaoPJValorID { get; set; }
    }
}
