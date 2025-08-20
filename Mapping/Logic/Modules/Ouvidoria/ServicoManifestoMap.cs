using Domain.Logic.Entities.Ouvidoria;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Ouvidoria
{
    public class ServicoManifestoMap : EntityTypeConfiguration<ServicoManifesto>
    {
        public ServicoManifestoMap()
        {
            // Primary Key
            HasKey(t => t.ServicoID);

            Property(t => t.ServicoID).IsRequired();

            // Table & Column Mappings
            ToTable("ServicoManifesto");
            Property(t => t.ServicoID).HasColumnName("ServicoID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Servico).WithOptional();
        }
    }
}