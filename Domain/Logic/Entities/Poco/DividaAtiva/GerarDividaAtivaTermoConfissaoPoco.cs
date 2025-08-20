namespace Domain.Logic.Entities.Poco.DividaAtiva
{
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class GerarDividaAtivaTermoConfissaoPoco : BaseEntity
    {
        public List<int> IdsProcessos { get; set; } = new List<int>();
        public int? QuantidadeParcelas { get; set; }
        public string NossoNumero { get; set; }
        public string NumeroProtocolo { get; set; }
        public decimal? ValorTermoConfissao { get; set; }
        public DateTime? DataCelebracaoTermoConfissao { get; set; }
        public DateTime? DataVencimentoPrimeiraParcela { get; set; }
        public int? BoletoHonorarioSucumbenciaID { get; set; }
        public bool ParcelamentoJaRealizado { get; set; }
        public bool ParcelamentoRealizadoNoSistemaLegado { get; set; }

        public List<GerarDividaAtivaTermoConfissaoParcelaPoco> ParcelasSistemaLegado { get; set; } = new List<GerarDividaAtivaTermoConfissaoParcelaPoco>();

        public override bool EstadoValido()
        {
            if (!IdsProcessos.Any())
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um processo!");

            if (ParcelamentoJaRealizado)
            {
                if (string.IsNullOrWhiteSpace(NumeroProtocolo))
                    AdicionarQuebraDeRegra("Obrigatório informar o número do termo!");

                if (ParcelamentoRealizadoNoSistemaLegado)
                {
                    if (!ValorTermoConfissao.HasValue || ValorTermoConfissao <= 0)
                        AdicionarQuebraDeRegra("Obrigatório informar o valor!");

                    if (!DataCelebracaoTermoConfissao.HasValue || DataCelebracaoTermoConfissao == MinValue)
                        AdicionarQuebraDeRegra("Obrigatório informar a data da celebração!");
                    else if (DataCelebracaoTermoConfissao > Today)
                        AdicionarQuebraDeRegra("A data da celebração não pode ser futura!");

                    if (!QuantidadeParcelas.HasValue || QuantidadeParcelas <= 0)
                        AdicionarQuebraDeRegra("Obrigatório informar a quantidade de parcelas!");

                    if (!ParcelasSistemaLegado.Any())
                        AdicionarQuebraDeRegra("Obrigatório informar as parcelas!");
                    else
                    {
                        var parcelasDuplicadasPorNumero = ParcelasSistemaLegado.GroupBy(p => p.NumeroParcela).ToList();
                        if (parcelasDuplicadasPorNumero.Any(p => p.Count() != 1))
                            AdicionarQuebraDeRegra($"As parcelas {string.Join(", ", parcelasDuplicadasPorNumero.Select(p => p.Key))} estão duplicadas!");

                        foreach (var parcela in ParcelasSistemaLegado)
                        {
                            parcela.EstadoValido();
                            if (parcela.EhValido)
                            {
                                var parcelaAnterior = ParcelasSistemaLegado.LastOrDefault(p => p.NumeroParcela < parcela.NumeroParcela);
                                if (parcelaAnterior == null || parcelaAnterior.ObterDataVencimento() < parcela.ObterDataVencimento()) continue;

                                AdicionarQuebraDeRegra($"O vencimento ({parcela.ObterDataVencimento().ToShortDateString()}) da parcela {parcela.NumeroParcela} deve ser maior que o vencimento ({parcelaAnterior.ObterDataVencimento().ToShortDateString()}) da parcela {parcelaAnterior.NumeroParcela}");
                            }

                            AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                        }
                    }
                }
                else if (string.IsNullOrWhiteSpace(NossoNumero))
                    AdicionarQuebraDeRegra("Obrigatório informar o nosso número!");
            }
            else
            {
                if (!QuantidadeParcelas.HasValue || QuantidadeParcelas <= 0)
                    AdicionarQuebraDeRegra("Obrigatório informar a quantidade de parcelas!");
            }

            return EhValido;
        }
    }
}