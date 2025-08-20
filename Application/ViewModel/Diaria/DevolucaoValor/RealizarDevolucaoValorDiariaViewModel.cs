namespace Application.ViewModel.Diaria.DevolucaoValor
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class RealizarDevolucaoValorDiariaViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string Beneficiario { get; set; }

        [Display(Name = "Comprovante de Pagamento:"), Required(ErrorMessage = "Campo obrigatório")]
        public NovoAnexoViewModel ComprovantePagamento { get; set; }

        [Display(Name = "Observações:"), AllowHtml]
        public string Observacao { get; set; }
    }
}