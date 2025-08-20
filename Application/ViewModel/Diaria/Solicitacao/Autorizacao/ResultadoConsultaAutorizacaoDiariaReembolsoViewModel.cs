namespace Application.ViewModel.Diaria.Solicitacao.Autorizacao
{
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class ResultadoConsultaAutorizacaoDiariaReembolsoViewModel
    {
        public Guid Codigo { get; set; }
        public int DiariaReembolsoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string PessoaFisica { get; set; }
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
        public bool Selecionado { get; set; }

        [Display(Name = "Valor Total para Reembolso:")]
        public decimal Valor { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Anexo:")]
        public Guid SumarioAnexoArquivoID { get; set; }
    }
}