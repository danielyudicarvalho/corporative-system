namespace Application.ViewModel.Diaria.PrestacaoConta.Conferencia
{
    using System;
    using System.Linq;
    using Base;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Diaria;
    public class ConferirPrestacaoContaDiariaViewModel : BaseViewModel
    {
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

        public IList<ResultadoConsultaConferirPrestacaoContaDiariaViewModel> DiariasPrestacoesConta { get; set; } = new List<ResultadoConsultaConferirPrestacaoContaDiariaViewModel>();

        public List<Guid> ObterIdsSelecionados()
        {
            return DiariasPrestacoesConta.Where(x => x.Selecionada).Select(x => x.Id).ToList();
        }
    }
}
