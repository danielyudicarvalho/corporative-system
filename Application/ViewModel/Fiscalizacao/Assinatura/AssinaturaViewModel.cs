namespace Application.ViewModel.Fiscalizacao.Assinatura
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Base;
    using Auto;
    using FichaVisita;
    public class AssinaturaViewModel : BaseViewModel
    {
        public string VersaoAssinador { get; set; }
        public int AutoInfracaoID { get; set; }

        [Display(Name = "Nº AI:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Auto de Infração:")]
        [Required(ErrorMessage = "Informe o PDF do Auto de Infração assiando digitalmente!")]
        public string Arquivo { get; set; }
        public List<ResultadoConsultaAIAguardandoAssinaturaViewModel> Autos { get; set; }
        public List<ResultadoFichaParaAssinaturaViewModel> Fichas { get; set; }
        public bool PossuiFichasPendentes => Fichas != null && Fichas.Any();
        public bool PossuiAutosPendentes => Autos != null && Autos.Any();
    }
}