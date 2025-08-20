using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Anuidade.BaixaAnuidadeOutroCrea
{
    public class ConsultaSolicitacaoBaixaAnuidadeViewModel : BaseViewModel
    {
        public ConsultaSolicitacaoBaixaAnuidadeViewModel()
        {
            Solicitacoes = new List<SolicitacaoBaixaAnuidadeViewModel>();
        }

        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Exercício:")]
        public int? Ano { get; set; }

        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoSolicitacaoBaixaAnuidade? SituacaoValorID { get; set; }

        [Display(Name = "Situação da Aprovação:")]
        public ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao? SituacaoAprovacaoValorID { get; set; }

        public List<SolicitacaoBaixaAnuidadeViewModel> Solicitacoes { get; set; }
    }
}