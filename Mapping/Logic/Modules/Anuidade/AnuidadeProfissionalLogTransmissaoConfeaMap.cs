namespace Mapping.Logic.Modules.Anuidade
{
    using Domain.Logic.Entities.Anuidade;
    using System.Data.Entity.ModelConfiguration;

    public class AnuidadeProfissionalLogTransmissaoConfeaMap : EntityTypeConfiguration<AnuidadeProfissionalLogTransmissaoConfea>
    {
        public AnuidadeProfissionalLogTransmissaoConfeaMap()
        {
            HasKey(t => t.AnuidadeProfissionalLogTransmissaoConfeaID);

            ToTable("AnuidadeProfissionalLogTransmissaoConfea", "dbo");

            HasOptional(x => x.Anuidade).WithMany(x => x.LogsTransmissaoConfea).HasForeignKey(x => x.AnuidadeProfissionalID);
            HasOptional(x => x.Parcela).WithMany(x => x.LogsTransmissaoConfea).HasForeignKey(x => x.AnuidadeProfissionalParcelaID);
        }
    }
}