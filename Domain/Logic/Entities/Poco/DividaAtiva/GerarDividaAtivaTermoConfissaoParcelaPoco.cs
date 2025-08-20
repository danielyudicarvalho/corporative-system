namespace Domain.Logic.Entities.Poco.DividaAtiva
{
    using Architecture;
    using ConstantTypes;
    using Financeiro.Boleto;
    using Galera.Financeiro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using System;
    using static System.DateTime;

    public class GerarDividaAtivaTermoConfissaoParcelaPoco : BaseEntity
    {
        public int NumeroParcela { get; set; }
        public string NossoNumeroParcela { get; set; }
        public DividaAtiva DividaAtiva { get; set; }

        public Boleto Boleto { get; set; }
        public BoletoGaleraPoco BoletoSistemaLegado { get; set; }

        public override bool EstadoValido()
        {
            if (NumeroParcela <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o número!");

            if (string.IsNullOrWhiteSpace(NossoNumeroParcela))
                AdicionarQuebraDeRegra("Obrigatório informar o nosso número!");

            if (Boleto == null && BoletoSistemaLegado == null)
                AdicionarQuebraDeRegra("O nosso número informado deve ser de boleto do sistema e-Crea ou do Sistema Legado!");
            else
            {
                var interessado = DividaAtiva.ObterInteressado();
                var cpfCnpj = Boleto?.PagadorPessoa.CpfCnpj ?? BoletoSistemaLegado?.Cpf;
                if (interessado != null && interessado.CpfCnpj != cpfCnpj)
                    AdicionarQuebraDeRegra($"O nosso número informado não pertence ao interessado {interessado}!");
            }

            return EhValido;
        }

        public DateTime? ObterDataPagamento()
        {
            return Boleto?.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ?? Boleto?.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE) ?? BoletoSistemaLegado?.DataPagamento;
        }

        public decimal? ObterValorPago()
        {
            return Boleto?.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ?? Boleto?.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE) ?? BoletoSistemaLegado?.ValorPago;
        }

        public DateTime ObterDataVencimento()
        {
            return Boleto?.DataVencimento ?? BoletoSistemaLegado?.Vencimento ?? MinValue;
        }

        public decimal ObterValor()
        {
            return Boleto?.Valor ?? BoletoSistemaLegado?.Valor ?? 0;
        }
    }
}