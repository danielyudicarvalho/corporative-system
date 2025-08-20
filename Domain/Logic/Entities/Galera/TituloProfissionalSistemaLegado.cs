namespace Domain.Logic.Entities.Galera
{
    public class TituloProfissionalSistemaLegado
    {
        public long Codigo { get; set; }
        public string Descricao { get; set; }

        public override string ToString()
        {
            return Descricao;
        }
    }
}