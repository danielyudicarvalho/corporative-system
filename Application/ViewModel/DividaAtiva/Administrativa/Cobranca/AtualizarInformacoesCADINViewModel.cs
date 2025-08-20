namespace Application.ViewModel.DividaAtiva.Administrativa.Cobranca
{
    using Base;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AtualizarInformacoesCADINViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }

        [Display(Name = "Tipo da Data:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoDataCADIN? TipoDataValorID { get; set; }

        [Display(Name = "Data:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? Data { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Justificativa { get; set; }
    }
}