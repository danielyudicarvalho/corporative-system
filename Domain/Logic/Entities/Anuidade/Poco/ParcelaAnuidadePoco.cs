namespace Domain.Logic.Entities.Anuidade.Poco
{
    using Architecture;
    using Cadastro;
    using ConstantTypes.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class ParcelaAnuidadePoco : BaseEntity
    {
        public ParcelaAnuidadePoco() { }

        public ParcelaAnuidadePoco(int quantidadeDeParcelas, decimal valor, DateTime dataVencimento)
        {
            QuantidadeDeParcelas = quantidadeDeParcelas;
            Valor = valor;
            DataVencimento = dataVencimento;
        }

        public ParcelaAnuidadePoco(decimal valor, DateTime dataVencimento, int parcela)
        {
            Parcela = parcela;
            Valor = valor;
            DataVencimento = dataVencimento;
        }

        public int Parcela { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public int QuantidadeDeParcelas { get; set; }
        public int TituloID { get; set; }
        public ETipoCriterioCobrancaAnuidade TipoCriterioCobrancaID { get; set; }
        public bool ParcelamentoNaoPodeUltrapassarExercicio { get; private set; }
        public decimal ValorMinimoParcela { get; set; }
        public Pessoa Pessoa { get; set; }
        public Dictionary<int, List<ParcelaAnuidadePoco>> Parcelas { get; set; } = new Dictionary<int, List<ParcelaAnuidadePoco>>();

        internal void MontarParcelas(int quantidadeParcelas, decimal valor, DateTime dataVencimentoPrimeiraParcela, bool naoPermiteUltrapasseExercicio, decimal valorMinimoParcela)
        {
            var parcelas = new Dictionary<int, List<ParcelaAnuidadePoco>>();

            ParcelamentoNaoPodeUltrapassarExercicio = naoPermiteUltrapasseExercicio;

            for (var i = 2; i <= quantidadeParcelas; i++)
            {
                parcelas.Add(i, new List<ParcelaAnuidadePoco>());
                for (var j = 1; j <= i; j++)
                {
                    var novoValor = valor;
                    novoValor = decimal.Round(novoValor / i, 2);
                    var parcelaAnterior = parcelas[i].LastOrDefault(p => p.Parcela < j);
                    var dataVencimento = j == 1 ? dataVencimentoPrimeiraParcela : parcelaAnterior.DataVencimento.NextMonth().LastDayOfMonth();

                    if (novoValor < valorMinimoParcela ||(ParcelamentoNaoPodeUltrapassarExercicio && dataVencimento > dataVencimentoPrimeiraParcela.LastDayOfYear()))
                    {
                        parcelas.Remove(i);
                        i = quantidadeParcelas;
                        break;
                    }

                    parcelas[i].Add(new ParcelaAnuidadePoco(novoValor, dataVencimento, j));

                    if (i > 1 && j == i)
                        parcelas[i][j - 1].Valor = decimal.Round(novoValor + (valor - novoValor * j), 2);
                }
            }

            Parcelas = parcelas;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}