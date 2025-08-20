namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using Financeiro.Boleto;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.ComponentModel.DataAnnotations;
    public class DividaAtivaFisicaPasso7ViewModel : DividaAtivaAdmFisicaPassoViewModel
    {
        [Display(Name = "Foi gerado boleto?")]
        public bool EstaEmPagamento { get; set; }

        [Display(Name = "Foi gerado termo de confissão?")]
        public bool FoiGeradoTermoConfissao { get; set; }

        [Display(Name = "Tipo de cobrança:")]
        [Required(ErrorMessage = "Informe o tipo de cobrança!")]
        public ETipoCobrancaDividaAtiva? TipoCobranca { get; set; }
        public List<SelectListItem> Tipos { get; set; }

        [Display(Name = "Nosso Número:"), StringLength(18, ErrorMessage = "Máximo 18 dígitos!")]
        [Required(ErrorMessage = "Informe o nosso número!")]
        public string NossoNumero { get; set; }

        public VisualizarBoletoViewModel Boleto
        {
            get { return boleto; }
            set
            {
                boleto = value;
                if (boleto != null)
                    NossoNumero = boleto.NossoNumero;

            }
        }

        private VisualizarBoletoViewModel boleto;
    }
}