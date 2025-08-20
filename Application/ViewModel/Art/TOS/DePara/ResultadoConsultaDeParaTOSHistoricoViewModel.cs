namespace Application.ViewModel.Art.TOS.DePara
{
    using Domain.Logic.ConstantTypes.Art;
    using System;

    public class ResultadoConsultaDeParaTOSHistoricoViewModel
    {
        public EAcaoTOS AcaoValorID { get; set; }
        public string NovaTOSCONFEA { get; set; }
        public DateTime DataCadastro { get; set; }
        public string NomeUsuarioCadastro { get; set; }
    }
}