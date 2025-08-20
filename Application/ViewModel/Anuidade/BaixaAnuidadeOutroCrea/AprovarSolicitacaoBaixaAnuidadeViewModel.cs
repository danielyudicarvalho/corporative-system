using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Anuidade.BaixaAnuidadeOutroCrea
{
    public class AprovarSolicitacaoBaixaAnuidadeViewModel
    {
        public AprovarSolicitacaoBaixaAnuidadeViewModel()
        {
            ParcelasJaPagas = new List<int>();
        }

        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public List<int> ParcelasJaPagas { get; set; }
        public SolicitacaoBaixaAnuidadeViewModel SolicitacaoBaixaAnuidade { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ESituacaoSolicitacaoBaixaAnuidadeAprovar? SituacaoAprovacaoValorID { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        public string Justificativa { get; set; }
    }
}