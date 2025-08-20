namespace Domain.Logic.Entities.Receituario
{
    using Architecture;
    public class NumeroBlocoReceitaAgronomica : BaseEntity
    {
        private const string _formatacaoTotalNumerosJaGerados = "0000";
        private const string _formatacaoProfissionalSistemaID = "000000";

        public NumeroBlocoReceitaAgronomica() { }

        public NumeroBlocoReceitaAgronomica(int totalNumerosJaGerados, int ano, int profissionalSistemaID)
        {
            NumeroReceita = $"{totalNumerosJaGerados.ToString(_formatacaoTotalNumerosJaGerados)}{ano}{profissionalSistemaID.ToString(_formatacaoProfissionalSistemaID)}";
        }

        public int BlocoReceitaAgronomicaID { get; set; }
        public string NumeroReceita { get; set; }
        public virtual BlocoReceitaAgronomica BlocoReceitaAgronomica { get; set; }
        public string NumeroReceitaFormatado => $"B{NumeroReceita}";

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(NumeroReceita))
                AdicionarQuebraDeRegra("Obrigatório informar o número da receita!");
            else if (NumeroReceita.Length != 14)
                AdicionarQuebraDeRegra("O número da receita está inválido!");

            return EhValido;
        }
    }
}