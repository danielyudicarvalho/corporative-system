namespace Application.ViewModel.Atendimento.Certidao.PF
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Application.ViewModel.Atendimento.Solicitacao.PF;
    public class ImprimirCertidaoComRegistroAtestadoViewModel : SolicitanteViewModel
    {
        [Display(Name = "Nº da Certidão:")]
        public int CertidaoPessoaFisicaID { get; set; }

        [Display(Name = "Nº do Processo:")]
        public string NumeroProtocoloFormatado { get; set; }
        public Guid Numero { get; set; }
        public Guid ArquivoID { get; set; }
        public int? SumarioAnexoID { get; set; }
    }
}
