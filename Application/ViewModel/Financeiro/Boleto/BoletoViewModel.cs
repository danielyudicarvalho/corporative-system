namespace Application.ViewModel.Financeiro.Boleto
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class BoletoViewModel : BaseViewModel
    {
        public int BoletoID { get; set; }
        public string NossoNumero { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime DataDocumento { get; set; }
        public int PagadorPessoaID { get; set; }
        public ECarteiraCobranca CarteiraCobrancaValorID { get; set; }
        public ESituacaoBoleto SituacaoValorID { get; set; }
        public string Mensagem { get; set; }
        public string MensagemCriteriosCobranca { get; set; }
        public int NumeroParcela { get; set; }
        public bool GeradoManual { get; set; }
        public DateTime? DataTransmissaoCaixa { get; set; }
        public DateTime? DataAlteracaoCaixa { get; set; }
        public DateTime? DataCancelamentoCaixa { get; set; }
        public bool BloqueiaImpressaoManutencao { get; protected set; }
        public bool PermiteCancelar { get; protected set; }
        public bool PermiteImpressao { get; protected set; }
        public bool PodeCancelar { get; protected set; }
        public bool PodeGerarBoletoResidual { get; protected set; }
        public bool PodeCancelarBoletoResidual { get; protected set; }
        public bool PodeEmitirSegundaVia { get; protected set; }
        public bool PodeEmitirSegundaViaParcelamentoDeAnuidade { get; protected set; }
        public string PagadorFormatado { get; protected set; }
        public IEnumerable<Guia> Guias { get; set; } = new List<Guia>();
    }
}