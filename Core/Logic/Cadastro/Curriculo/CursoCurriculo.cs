using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Cadastro.Curriculo
{
    public class CursoCurriculo
    {
        public int CursoCurriculoID { get; set; }
        public int CurriculoID { get; set; }
        public string Descricao { get; set; }
        public int  AnoInicio { get; set; }
        public int? AnoTermino { get; set; }
        public ESituacaoCursoCurriculo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
                
        public virtual Curriculo Curriculo { get; set; }
    }
}