namespace Application.ViewModel.Anuidade.Imprimir
{
    public class BoletoImpressaoAnuidadeViewModel
    {
        public int NumeroParcela { get; set; }
        public int BoletoID { get; set; }
        public int PagadorPessoaID { get; set; }
        public bool PermiteImpressao { get; protected set; }
        public bool PodeGerarBoletoResidual { get; protected set; }
        public bool PodeCancelarBoletoResidual { get; protected set; }
        public bool PodeEmitirSegundaVia { get; protected set; }
        public bool PodeEmitirSegundaViaParcelamentoDeAnuidade { get; protected set; }
    }
}