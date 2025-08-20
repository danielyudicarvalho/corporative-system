namespace Application.ViewModel.Reuniao.Votacao
{
    using Base;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    public class ItemReuniaoViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int ReuniaoItemID { get; set; }

        [Display(Name = "Item Pai:")]
        public string ResumoItemPai { get; set; }

        [Display(Name = "Resumo:"), AllowHtml, Required(ErrorMessage = "Campo obrigatório!")]
        public string Resumo { get; set; }

        [Display(Name = "Ação:")]
        public EAcaoReuniaoPautaItem? AcaoValorID { get; set; }
    }
}