using System.Collections.Generic;
using Application.ViewModel.Base;
using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Application.ViewModel.Anuidade.BaixaAnuidadeOutroCrea
{
    public class InformarPagamentoParcelaViewModel : BaseViewModel
    {
        public InformarPagamentoParcelaViewModel()
        {
            ParcelasJaPagas = new List<int>();
            Anexos = new List<Anexo>();
        }

        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public List<int> ParcelasJaPagas { get; set; }
        public List<Anexo> Anexos { get; set; }
        public SolicitacaoBaixaAnuidadeViewModel SolicitacaoBaixaAnuidade { get; set; }
    }
}