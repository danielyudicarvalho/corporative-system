namespace Application.ViewModel.DividaAtiva.Executiva
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    public class SelecionarProcessoDividaCDAViewModel
    {
        [Display(Name = "CPF/CNPJ Executado:")]
        [Required(ErrorMessage = "Informe o CPF/CNPJ!")]
        public string CpfCnpjInteressado { get; set; }
        public List<ResultadoConsultaDividaAtivaCDAGeradaViewModel> DividaAtivaCDAs { get; set; }
        public List<int> ObterIDsCDAsSelecionas()
        {
            return DividaAtivaCDAs?.Where(t => t.Selecionado).Select(x => x.DividaAtivaID).ToList();
        }
    }
}
