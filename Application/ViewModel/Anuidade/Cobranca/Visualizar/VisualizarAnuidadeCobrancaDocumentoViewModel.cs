namespace Application.ViewModel.Anuidade.Cobranca.Visualizar
{
    using Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarAnuidadeCobrancaDocumentoViewModel
    {
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NomeUsuarioCadastro { get; set; }
        public string NomeUsuarioAtualizacao { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public string TextoProcessoAdmDocumento { get; set; }

        [Display(Name = "Tipo do Documento:")]
        public ETipoDocumentoAnuidadeCobranca TipoDocumentoValorID { get; set; }

        [Display(Name = "Número Ofício:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Tipo da Assinatura:")]
        public ETipoAssinaturaDocumento TipoAssinaturaDocumentoValorID { get; set; }

        [Display(Name = "Usuário Assinatura:")]
        public string NomeUsuarioAssinatura { get; set; }

        [Display(Name = "Data Assinatura:")]
        public DateTime? DataAssinatura { get; set; }
    }
}