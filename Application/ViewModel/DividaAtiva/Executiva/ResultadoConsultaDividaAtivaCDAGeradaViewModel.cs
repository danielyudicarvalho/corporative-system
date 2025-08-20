namespace Application.ViewModel.DividaAtiva.Executiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;

    public class ResultadoConsultaDividaAtivaCDAGeradaViewModel
    {
        public bool Selecionado { get; set; }
        public int DividaAtivaID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocolo { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public string CpfCnpjInteressado { get; set; }
        public string NomeInteressado { get; set; }
        public ESituacaoDividaAtiva SituacaoValorID { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataEmissao { get; set; }
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }
        public DateTime? DataVencimentoBoleto { get; set; }
    }
}