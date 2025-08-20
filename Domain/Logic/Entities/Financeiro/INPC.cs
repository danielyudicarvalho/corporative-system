namespace Domain.Logic.Entities.Financeiro
{
    using Commons.Util;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class INPC : BaseEntity
    {
        public int INPCID { get; set; }
        public int MesReferencia { get; set; }
        public int AnoReferencia { get; set; }
        public decimal Porcentagem { get; set; }
        public ESituacaoINPC SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        private string descricaoCalculo;
        private decimal valorCalculado;

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public DateTime DataInpc(int dia) => new DateTime(AnoReferencia, MesReferencia, dia);

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
        public void ValidarPeriodoDoCalculo(DateTime dataInicial, DateTime dataFinal, List<INPC> inpcs)
        {
            if (dataInicial.Date > dataFinal)
                AdicionarQuebraDeRegra("A data inicial não pode ser maior que a data final!");

            if (dataInicial.DiferencaDeMeses(dataFinal) > inpcs.Count + 1)
                AdicionarQuebraDeRegra("INPC não foi cadastrado para o período informado!");
        }
        public decimal CalcularINPC(DateTime dataInicial, DateTime dataFinal, decimal valor, List<INPC> inpcs)
        {
            CalcularINPCNoPeriodo(dataInicial, dataFinal, valor, inpcs);
            return valorCalculado;
        }
        public string ObterDescricaoINPCs(DateTime dataInicial, DateTime dataFinal, decimal valor, List<INPC> inpcs)
        {
            CalcularINPCNoPeriodo(dataInicial, dataFinal, valor, inpcs);
            return descricaoCalculo;
        }

        public string ObterProvaDoCalculo()
        {
            return descricaoCalculo;
        }

        private decimal ObterFatorMultiplicacao()
        {
            if (Porcentagem < 0)
                return 1 + (-1)*(Porcentagem / 100);

            return 1 + (Porcentagem / 100);
        }

        private decimal ObterEmPercentual(decimal fatorMultiplicacao)
        {
            return decimal.Round((fatorMultiplicacao - 1) * 100, 4);
        }

        private void CalcularINPCNoPeriodo(DateTime dataInicial, DateTime dataFinal, decimal valor, List<INPC> inpcs)
        {
            valorCalculado = 0;
            descricaoCalculo = string.Empty;

            var valorTotal = valor;

            if (!inpcs.Any()) return;

            var fatorMultiplicacao = 1m;

            foreach (var inpc in inpcs)
            {
                var valorIndice = valorTotal * inpc.Porcentagem / 100;
                var valorPeriodo = decimal.Round(valorIndice, 4);
                valorTotal += valorPeriodo;

                valorCalculado += valorPeriodo;

                if (inpc.Porcentagem == 0)
                    continue;

                if (inpc.Porcentagem < 0)
                    fatorMultiplicacao /= inpc.ObterFatorMultiplicacao();
                else if (inpc.Porcentagem > 0)
                    fatorMultiplicacao *= inpc.ObterFatorMultiplicacao();
            }

            valorCalculado = decimal.Round(valorCalculado, 2);
            fatorMultiplicacao = decimal.Round(fatorMultiplicacao, 4);

            descricaoCalculo += $"INPC's utilizados entre <b>{dataInicial.ToShortDateString()}</b> e <b>{dataFinal.ToShortDateString()}</b>:<br><br>";
            descricaoCalculo += $"Percentual correspondente <b>{ObterEmPercentual(fatorMultiplicacao)}</b>% Fator de Multiplicação <b>{fatorMultiplicacao}</b></br>";
            //descricaoCalculo += $"{string.Join(", ", inpcs.OrderBy(x => x.AnoReferencia).ThenBy(x => x.MesReferencia).Select(inpc => $"{((EMes)inpc.MesReferencia).Descricao()}-{inpc.AnoReferencia}: <b>{inpc.Porcentagem}%</b>"))}<br><br>";
            descricaoCalculo += $"Valor INPC: <b>{valorCalculado:C}</b><br>";
        }
    }
}