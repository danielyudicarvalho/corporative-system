namespace Application.ViewModel.DividaAtiva.Executiva
{
    using System;
    using System.Collections.Generic;
    using Base;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using System.Linq;
    public class CadastrarProcessosFisicosCobrancaExecutivaViewModel : BaseViewModel
    {

        [Display(Name = "Tipo do processo:")]
        [Required(ErrorMessage = "Informe o Tipo do processo!")]
        public ETipoProcessoDividaAtivaPesquisa? TipoProcessoValorID { get; set; }

        [Display(Name = "Número do processo judicial:")]
        [Required(ErrorMessage = "Informe o Número do processo!")]
        [StringLength(50,ErrorMessage = "Máximo 50 caractéres!")]
        public string NumeroProcessoJudicial { get; set; }

        [Display(Name = "Data da distribuição:")]
        [Required(ErrorMessage = "Informe a Data da distribuição!")]
        public DateTime? DataDistribuicao { get; set; }

        [Display(Name = "Data da petição inicial:")]
        [Required(ErrorMessage = "Informe a Data da petição!")]
        public DateTime? DataPeticao { get; set; }

        [Display(Name = "Foro:")]
        [Required(ErrorMessage = "Informe o Foro!")]
        public int? OrgaoJulgadorID { get; set; }
        public List<SelectListItem> Orgaos { get; set; }

        [Display(Name = "Valor inicial:")]
        [Required(ErrorMessage = "Informe o Valor inicial!")]
        public decimal? Valor { get; set; }

        public List<ResultadoConsultaDividaAtivaCDAGeradaViewModel> DividaAtivaCDAs { get; set; }
        public List<int> ObterIDsCDAsSelecionas()
        {
            return DividaAtivaCDAs?.Where(t => t.Selecionado).Select(x => x.DividaAtivaID).ToList();
        }
    }
}
