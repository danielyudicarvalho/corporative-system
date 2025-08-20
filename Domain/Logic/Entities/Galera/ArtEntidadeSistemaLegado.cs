namespace Domain.Logic.Entities.Galera
{
    public class ArtEntidadeSistemaLegado
    {
        public int Sequencia { get; set; }
        public string Descricao { get; set; }

        public override string ToString()
        {
            return Descricao;
        }
    }
}