namespace Application.ViewModel.Diaria.Solicitacao.Passo
{
    using Cadastro.Pessoa;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class Passo1DadosBeneficiarioViewModel : PassoSolicitacaoDiariaViewModel
    {
        public List<SelectListItem> TiposBeneficiario { get; set; } = new List<SelectListItem>();

        [Display(Name = "Beneficiário:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? PessoaFisicaID { get; set; }
        public List<PessoaFisicaViewModel> Beneficiarios { get; set; } = new List<PessoaFisicaViewModel>();

        [Display(Name = "Tipo da Participação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public new ETipoParticipacao? TipoParticipacaoValorID { get; set; }

        public string ObterProximoPasso()
        {
            return TipoParticipacaoValorID != ETipoParticipacao.Serviços_de_interesse_do_Sistema_CONFEA__CREA ? "Passo2" : "Passo3";
        }
    }
}