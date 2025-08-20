using System;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Fiscalizacao.Auto
{
    public class ResultadoConsultaAIAguardandoAssinaturaViewModel
    {
        public int AutoInfracaoID { get; set; }

        [Display(Name = "Nº AI:")]
        public string NumeroProtocolo { get; set; }
        public string CpfCnpj { get; set; }
        public string NomeAutuado { get; set; }
        public DateTime DataCadastro { get; set; }
        public Guid Numero { get; set; }
    }
}
