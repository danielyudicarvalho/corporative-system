namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProtocoloMap : EntityTypeConfiguration<Protocolo>
    {
        public ProtocoloMap()
        {
            HasKey(t => t.ProtocoloID);

            Property(t => t.Tipo).IsRequired().HasMaxLength(1);
            Property(t => t.NumeroProtocolo).IsOptional().HasDatabaseGeneratedOption(DatabaseGeneratedOption.Computed);

            ToTable("Protocolo", "dbo");

            HasOptional(x => x.ProtocoloPai).WithMany(x => x.ProtocolosFilhos).HasForeignKey(x => x.ProtocoloPaiID);
        }
    }
}