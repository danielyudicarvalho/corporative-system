namespace Application.ViewModel.DividaAtiva.Executiva.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;

    public class ResultadoConsultaCobrancaDividaAtivaExecutivaViewModel
    {
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public int DividaAtivaID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public string NumeroProcessoJudicial { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public string CpfCnpjInteressado { get; set; }
        public string NomeInteressado { get; set; }
        public ESituacaoDividaAtivaExecutiva SituacaoValorID { get; set; }
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }
        public DateTime? DataDistribuicao { get; set; }
    }
}