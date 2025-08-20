namespace Application.ViewModel.Diaria.Financeiro
{
    using Application.ViewModel.Base;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using System;
    using System.ComponentModel.DataAnnotations;
    public class InformarPagamentoDiariaViewModel : BaseViewModel
    {
        public bool EhVisualizacao { get; set; }
        public int DiariaSolicitacaoID { get; set; }

        [Required(ErrorMessage ="Informe a data do pagamento!")]
        [Display(Name = "Data do pagamento:")]
        public DateTime? DataPagamento { get; set; }

        public NovoAnexoViewModel Anexo { get; set; }
    }
}
