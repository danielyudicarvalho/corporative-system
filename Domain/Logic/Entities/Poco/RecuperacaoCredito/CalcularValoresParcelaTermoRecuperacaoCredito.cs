namespace Domain.Logic.Entities.Poco.RecuperacaoCredito
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Fiscalizacao;
    using System;
    using static System.DateTime;

    public class CalcularValoresParcelaTermoRecuperacaoCredito : BaseEntity
    {
        public int RecuperacaoCreditoID { get; set; }
        public ETipoDividaRecuperacaoCredito TipoDividaRecuperacaoCreditoValorID { get; set; }
        public int? ProcessoAIPenalidadeID { get; set; }
        public ESituacaoPenalidadeRecuperacaoCreditoProcessoAI? ProcessoAISituacaoPenalidadeValorID { get; set; }
        public decimal ValorParcela { get; set; }
        public DateTime DataVencimento { get; set; }
        public int Numero { get; set; }
        public Penalidade ProcessoAIPenalidade { get; set; }

        public override bool EstadoValido()
        {
            if (DataVencimento == MinValue)
                AdicionarQuebraDeRegra($"Obrigatório informar a Data de Vencimento da Parcela {Numero}!");

            if (ValorParcela <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o Valor da Parcela {Numero} do Termo!");

            if (TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração) return EhValido;

            if (!ProcessoAIPenalidadeID.HasValue || ProcessoAIPenalidade == null)
                AdicionarQuebraDeRegra($"Obrigatório informar a Penalidade!");

            if (!ProcessoAISituacaoPenalidadeValorID.HasValue)
                AdicionarQuebraDeRegra($"Obrigatório informar a Situação da Penalidade!");

            return EhValido;
        }
    }
}