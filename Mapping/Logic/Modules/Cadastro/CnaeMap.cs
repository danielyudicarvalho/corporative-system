using Domain.Logic.Entities.Cadastro;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Cadastro
{
    public class CnaeMap : EntityTypeConfiguration<Cnae>
    {
        public CnaeMap()
        {
            ToTable("Cnae", "dbo");

            // Primary Key
            this.HasKey(t => t.CnaeID);
            
            this.Property(t => t.VersaoID)
                .IsRequired();
            
            this.Property(t => t.Classe)
                .IsRequired()
                .HasMaxLength(8);

            this.Property(t => t.Denominacao)
                .IsRequired()
                .HasMaxLength(156);


            HasRequired(x => x.Versao).WithMany().HasForeignKey(u => u.VersaoID);
        }
    }
}
