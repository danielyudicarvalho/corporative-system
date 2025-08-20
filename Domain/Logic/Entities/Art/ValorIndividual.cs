namespace Domain.Logic.Entities.Art
{
    public class ValorIndividual
    {
        public ValorIndividual() { }

        public ValorIndividual(int contratanteArtID, decimal valor)
        {
            ContratanteArtID = contratanteArtID;
            Valor = valor;
        }

        public int ContratanteArtID { get; set; }
        public decimal Valor { get; set; }
    }
}