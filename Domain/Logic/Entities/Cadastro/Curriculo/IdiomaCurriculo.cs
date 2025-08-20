using Domain.Logic.ConstantTypes;
using System;

namespace Domain.Logic.Entities.Cadastro.Curriculo
{
    public class IdiomaCurriculo
    {
        public int IdiomaCurriculoID { get; set; }
        public int CurriculoID { get; set; }
        public int IdiomaID { get; set; }
        public ENivelConhecimentoIdioma NivelValorID { get; set; }
        public ESituacaoIdiomaCurriculo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Curriculo Curriculo { get; set; }
        public virtual Idioma Idioma { get; set; }
    }
}