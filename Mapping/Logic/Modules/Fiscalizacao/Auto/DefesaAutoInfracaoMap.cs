namespace Mapping.Logic.Modules.Fiscalizacao.Auto
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    public class DefesaAutoInfracaoMap : EntityTypeConfiguration<DefesaAutoInfracao>
    {
        public DefesaAutoInfracaoMap()
        {
            // Primary Key
            HasKey(t => t.DefesaAutoInfracaoID);

            // Table & Column Mappings
            ToTable("DefesaAutoInfracao");
            Property(t => t.DefesaAutoInfracaoID).HasColumnName("DefesaAutoInfracaoID");
            Property(t => t.AutoInfracaoID).HasColumnName("AutoInfracaoID");
            Property(t => t.DefesaRecursoID).HasColumnName("DefesaRecursoID");

            HasRequired(t => t.AutoInfracao).WithMany(t => t.Defesas).HasForeignKey(t => t.AutoInfracaoID);
            HasRequired(t => t.DefesaRecurso).WithMany(t => t.DefesasAutosInfracao).HasForeignKey(t => t.DefesaRecursoID);
            HasOptional(x => x.Complementacao).WithMany(x => x.Defesas)
                .HasForeignKey(x => x.AutoInfracaoComplementacaoID);
        }
    }
}
