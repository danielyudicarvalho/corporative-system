namespace Application.ViewModel.DividaAtiva.Executiva.Envio
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Processo.Administrativo;

    public class ResultadoConsultaExecutadoEnviarProcessoExecucaoFiscalViewModel
    {
        public ProcessoAdmInteressadoViewModel Executado { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
    }
}