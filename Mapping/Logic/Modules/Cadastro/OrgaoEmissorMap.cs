using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro;

namespace Mapping.Logic.Modules.Cadastro
{
    public class OrgaoEmissorMap : EntityTypeConfiguration<OrgaoEmissor>
    {
        public OrgaoEmissorMap()
        {
            // Primary Key
            this.HasKey(t => t.OrgaoEmissorID);

            ToTable("OrgaoEmissor", "dbo");

            // Properties

            this.Property(t => t.Sigla)
                .IsRequired()
                .HasMaxLength(20);

            this.Property(t => t.Nome)
                .HasMaxLength(156);
        }
    }
}
