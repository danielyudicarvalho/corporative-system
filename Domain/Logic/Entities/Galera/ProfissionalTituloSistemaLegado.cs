namespace Domain.Logic.Entities.Galera
{
    public class ProfissionalTituloSistemaLegado //tabela crt16_titulo
    {
        public int ProfissionalTituloSistemaLegadoID { get; set; }
        public long TituloProfissionalID { get; set; }
        public int ProfissionalSistemaID { get; set; }

        public virtual ProfissionalSistemaLegado ProfissionalSistema { get; set; }
        public virtual TituloProfissionalSistemaLegado Titulo { get; set; }
    }
}