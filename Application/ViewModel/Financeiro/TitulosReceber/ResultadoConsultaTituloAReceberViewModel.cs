namespace Application.ViewModel.Financeiro.TitulosReceber
{
    using Boleto;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaTituloAReceberViewModel
    {
        public int TituloID { get; set; }
        public string Cliente { get; set; }
        public string Servico { get; set; }
        public ETipoCriterioCobranca TipoCriterioCobrancaID { get; set; }
        public string GrupoParticionamento { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        public int TotalParcelas { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoTitulo SituacaoValorID { get; set; }
        public bool PermiteCancelamento { get; protected set; }
        public bool PermiteAtivar { get; protected set; }
        public bool PermiteBaixaManual { get; protected set; }

        public List<ResultadoConsultaBoletoViewModel> Boletos { get; set; } = new List<ResultadoConsultaBoletoViewModel>();
    }
}