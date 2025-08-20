using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro;

namespace Mapping.Logic.Modules.Cadastro
{
    public class PaisMap : EntityTypeConfiguration<Pais>
    {
        public PaisMap()
        {
            // Primary Key
            this.HasKey(t => t.PaisID);

            // Properties

            this.Property(t => t.SiglaAnterior)
                .IsRequired()
                .IsFixedLength()
                .HasMaxLength(2);


            this.Property(t => t.Sigla)
                .IsRequired()
                .IsFixedLength()
                .HasMaxLength(3);

            this.Property(t => t.Nome)
                .HasMaxLength(256);

            this.Property(t => t.CodigoISO)
                .IsRequired();
        }
    }
}
