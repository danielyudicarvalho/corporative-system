namespace Application.ViewModel.Processo.Administrativo.Documento.Assinatura
{
    using Base;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaDocumentoJaAssinadoProcessoAdmViewModel : BaseViewModel
    {
        [Display(Name = "Protocolo:")]
        public string NumeroProtocoloDocumentoAssinado { get; set; }

        [Display(Name = "Tipo da Assinatura:")]
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }

        [Display(Name = "Período Assinatura:")]
        public DateTime? PeriodoAssinaturaInicial { get; set; }

        [Display(Name = "Período Assinatura:")]
        public DateTime? PeriodoAssinaturaFinal { get; set; }
    

        public List<ProcessoAdmControleAssinaturaViewModel> AssinaturasJaRealizada { get; set; } = new List<ProcessoAdmControleAssinaturaViewModel>();

    }

   
}