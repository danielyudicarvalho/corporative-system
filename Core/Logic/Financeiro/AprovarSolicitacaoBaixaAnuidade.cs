using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Financeiro
{
    [Serializable]
    public class AprovarSolicitacaoBaixaAnuidade
    {
        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeAprovar? SituacaoValorID { get; set; }
        public string Justificativa { get; set; }
    }
}