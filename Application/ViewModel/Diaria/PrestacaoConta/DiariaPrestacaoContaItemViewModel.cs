namespace Application.ViewModel.Diaria.PrestacaoConta
{
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Collections.Generic;
    public class DiariaPrestacaoContaItemViewModel
    {
        public int DiariaSolicitacaoRoteiroID { get; set; }

        [Display(Name = "Roteiro:")]
        public string Roteiro { get; set; }

        [Display(Name = "Meio de transporte:")]
        public EMeioTransporte MeioTransporteValorID { get; set; }

        [Display(Name = "Placa:")]
        [Required(ErrorMessage = "Informe a placa do veículo!")]
        public string Placa { get; set; }

        [Display(Name = "Modelo:")]
        [Required(ErrorMessage = "Informe o modelo do veículo!")]
        public string Modelo { get; set; }
        [Display(Name = "Marca:")]
        [Required(ErrorMessage = "Informe a marca do veículo!")]
        public string Marca { get; set; }
        public List<AnexoPrestacaoContaViewModel> Anexos { get; set; } = new List<AnexoPrestacaoContaViewModel>();
    }
}
