namespace Application.ViewModel.Diaria.Solicitacao.Passo
{
    using Base;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class PassoSolicitacaoDiariaViewModel : BaseViewModel
    {
        public int DiariaSolicitacaoID { get; set; }
        public string PessoaFisica { get; set; }

        [Display(Name = "Solicitação Anterior:")]
        public string NumeroProtocoloFormatadoPai { get; set; }

        [Display(Name = "Tipo do Beneficiário:")]
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }

        [Display(Name = "Tipo da Participação:")]
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }

        [Display(Name = "Data Início Evento/Reunião:")]
        public DateTime? DataInicioEventoReuniao { get; set; }

        //public string IndexRetorno => TemPermissao("IndexBeneficiario", "DiariaSolicitacao") ? "IndexBeneficiario" : "Index";
        public string IndexRetorno => TemPermissao("Index", "DiariaSolicitacao") ? "Index" : "IndexBeneficiario";

    }
}