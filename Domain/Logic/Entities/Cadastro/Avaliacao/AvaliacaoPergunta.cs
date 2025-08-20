using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Cadastro.Avaliacao
{
    public class AvaliacaoPergunta
    {
        public int AvaliacaoID { get; set; }
        public int PerguntaID { get; set; }
        public ETipoCompetencia TipoCompetenciaValorID { get; set; }

        public virtual Avaliacao Avaliacao { get; set; }
        public virtual Pergunta Pergunta { get; set; }
    }
}
