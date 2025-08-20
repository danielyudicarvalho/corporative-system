namespace Application.ViewModel.Diaria.Solicitacao.Autorizacao
{
    using Base;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class AutorizacaoDiariaSolicitacaoViewModel : BaseViewModel
    {
        public AutorizacaoDiariaSolicitacaoViewModel() { }

        public AutorizacaoDiariaSolicitacaoViewModel(List<SelectListItem> motivosIndeferimentoDiaria, List<SelectListItem> motivosIndeferimentoReembolso)
        {
            IndeferirSolicitacaoViewModel = new AutorizarIndeferirDiariaSolicitacaoViewModel { MotivosIndeferimento = motivosIndeferimentoDiaria };
            IndeferirReembolsoViewModel = new IndeferirDiariaReembolsoViewModel { MotivosIndeferimento = motivosIndeferimentoReembolso };
        }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF do Beneficiário:")]
        public string CPFBeneficiario { get; set; }

        [Display(Name = "Nome do Beneficiário:")]
        public string NomeBeneficiario { get; set; }

        [Display(Name = "Tipo Beneficiário:")]
        public ETipoBeneficiario? TipoBeneficiarioValorID { get; set; }

        [Display(Name = "Tipo Participação:")]
        public ETipoParticipacao? TipoParticipacaoValorID { get; set; }

        public List<ResultadoConsultaAutorizacaoDiariaSolicitacaoViewModel> Solicitacoes { get; set; } = new List<ResultadoConsultaAutorizacaoDiariaSolicitacaoViewModel>();
        public List<ResultadoConsultaAutorizacaoDiariaReembolsoViewModel> Reembolsos { get; set; } = new List<ResultadoConsultaAutorizacaoDiariaReembolsoViewModel>();

        public IEnumerable<ResultadoConsultaAutorizacaoDiariaSolicitacaoViewModel> SolicitacoesSelecionadas => Solicitacoes.Where(x => x.Selecionada);
        public IEnumerable<ResultadoConsultaAutorizacaoDiariaReembolsoViewModel> ReembolsosSelecionados => Reembolsos.Where(x => x.Selecionado);

        public AutorizarIndeferirDiariaSolicitacaoViewModel IndeferirSolicitacaoViewModel { get; set; }
        public IndeferirDiariaReembolsoViewModel IndeferirReembolsoViewModel { get; set; }
    }
}