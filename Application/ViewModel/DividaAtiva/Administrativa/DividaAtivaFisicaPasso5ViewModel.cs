namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class DividaAtivaFisicaPasso5ViewModel : DividaAtivaAdmFisicaPassoViewModel
    {

        [Display(Name = "Foi Enviado ao CADIN?")]
        public bool FoiEnviadoAoCadin { get; set; }

        [Display(Name = "Data de Envio:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataEnvio { get; set; }

        [Display(Name = "Numero do AR:"), MaxLength(16, ErrorMessage = "Máximo 13 caracteres!")]
        public string NumeroAR { get; set; }

        [Display(Name = "Data de Recebimento do AR:")]
        public DateTime? DataRecebimentoAR { get; set; }

        [Display(Name = "Data da Postagem do AR:")]
        public DateTime? DataPostagemAR { get; set; }

        [Display(Name = "Data de Inclusão:")]
        public DateTime? DataInclusao { get; set; }

        [Display(Name = "Data de Suspensão:")]
        public DateTime? DataSuspensao { get; set; }

        [Display(Name = "Data de Reativação:")]
        public DateTime? DataReativacao { get; set; }

        [Display(Name = "Data de Exclusão:")]
        public DateTime? DataExclusao { get; set; }

    }
}