namespace Application.ViewModel.Financeiro.Boleto
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;

    public class VisualizarBoletoViewModel
    {
        public int BoletoID { get; set; }
        public int TituloID { get; set; }
        public string IdentificacaoARTOuProtocolo { get; set; }
        public string NumeroParcelaComTotalParcelas { get; set; }
        public int? RemessaID { get; set; }
        public string NumeroRemessa { get; set; }
        public DateTime? DataPagamento { get; set; }
        public decimal? ValorPago { get; set; }
        public string NovoNossoNumero { get; set; }
        public string NumeroProtocoloFormatadoConfissaoDivida { get; set; }
        public string CorresponsavelFormatado { get; set; }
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
        public string PagadorFormatado { get; set; }
        public EBanco BancoID { get; set; }

        public string UsuarioCadastro { get; set; }

        public bool EstaVencido { get; protected set; }
        public bool PermiteImpressao { get; protected set; }
        public bool PodeCancelar { get; protected set; }
        public bool PodeGerarBoletoResidual { get; protected set; }
        public bool PodeCancelarBoletoResidual { get; protected set; }
        public bool PodeEmitirSegundaVia { get; protected set; }
        public bool BloqueiaImpressaoManutencao { get; protected set; }
        public bool BloqueiaSegundaViaManutencao { get; protected set; }
        public bool PodeEmitirSegundaViaParcelamentoDeAnuidade { get; protected set; }
        public bool PodeSerBaixadoPorRetornoBancario { get; protected set; }
        public bool PodeCancelarBaixaPorRetornoOnLine { get; protected set; }

        public List<string> CriteriosCobrancas { get; set; } = new List<string>();
        public List<string> JulgamentosProcessoAI { get; set; } = new List<string>();
        public List<string> AutosInfracao { get; set; } = new List<string>();
    }
}