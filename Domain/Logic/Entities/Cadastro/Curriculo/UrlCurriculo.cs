using Domain.Logic.ConstantTypes;
using System;

namespace Domain.Logic.Entities.Cadastro.Curriculo
{
    public class UrlCurriculo
    {
        public int UrlCurriculoID { get; set; }
        public int CurriculoID { get; set; }
        public string Url { get; set; }
        public ESituacaoUrlCurriculo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        
        public virtual Curriculo Curriculo { get; set; }
    }
}