using System;
using System.Collections.Generic;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidadeParcelaViewModel : BaseViewModel
    {
        public SolicitacaoBaixaAnuidadeParcelaViewModel()
        {
            Historico = new List<SolicitacaoBaixaAnuidadeParcelaHistoricoViewModel>();
        }

        public int SolicitacaoBaixaAnuidadeParcelaID { get; set; }
        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime DataVencimento { get; set; }
        public int NumeroParcela { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcela SituacaoValorID { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao? SituacaoAprovacaoValorID { get; set; }

        public List<SolicitacaoBaixaAnuidadeParcelaHistoricoViewModel> Historico { get; set; }
    }
}