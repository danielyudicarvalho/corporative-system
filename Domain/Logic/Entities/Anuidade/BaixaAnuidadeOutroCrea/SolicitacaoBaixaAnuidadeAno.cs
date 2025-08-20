using Domain.Architecture;

namespace Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidadeAno : BaseEntity
    {
        public int SolicitacaoBaixaAnuidadeAnoID { get; set; }
        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public int Ano { get; set; }

        public virtual SolicitacaoBaixaAnuidade SolicitacaoBaixaAnuidade { get; set; }

        public override bool EstadoValido()
        {
            if (Ano > 0 && Ano.ToString().Length >= 4) return EhValido;

            AdicionarQuebraDeRegra("Informe um exercício válido!");
            return EhValido;
        }
    }
}