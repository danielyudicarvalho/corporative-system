namespace Core.Logic.Receituario
{
    public class NumeroBlocoReceitaAgronomica
    {
        public int BlocoReceitaAgronomicaID { get; set; }
        public string NumeroReceita { get; set; }

        public virtual BlocoReceitaAgronomica BlocoReceitaAgronomica { get; set; }

        public string NumeroReceitaFormatado => $"B{NumeroReceita}";
    }
}
