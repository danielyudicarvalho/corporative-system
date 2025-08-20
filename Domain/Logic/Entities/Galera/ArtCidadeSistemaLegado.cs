namespace Domain.Logic.Entities.Galera
{
    public class ArtCidadeSistemaLegado
    {
        public long Codigo { get; set; }
        public string Cidade { get; set; }
        public string Uf { get; set; }

        public override string ToString()
        {
            return $"{Cidade}/{Uf}";
        }
    }
}