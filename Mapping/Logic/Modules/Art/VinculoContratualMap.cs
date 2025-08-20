namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class VinculoContratualMap : EntityTypeConfiguration<VinculoContratual>
    {
        public VinculoContratualMap()
        {
            // Primary Key
            this.HasKey(t => t.ContratanteArtID);

            // Properties

            // Table & Column Mappings
            this.ToTable("VinculoContratual");
            this.Property(t => t.ContratanteArtID).HasColumnName("ContratanteArtID");
            this.Property(t => t.DesignacaoCargoFuncao).HasColumnName("DesignacaoCargoFuncao");
            this.Property(t => t.TipoVinculoValorID).HasColumnName("TipoVinculoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataInicio).HasColumnName("DataInicio");
            this.Property(t => t.PrevisaoTermino).HasColumnName("PrevisaoTermino");
            this.Property(t => t.EnderecoArtID).HasColumnName("EnderecoArtID");

            // Relationships
            HasOptional(x => x.UnidadeAdministrativa).WithMany().HasForeignKey(x => x.UnidadeAdministrativaID);
            HasRequired(x => x.EnderecoArt).WithMany(x => x.VinculosContratuais).HasForeignKey(x => x.EnderecoArtID);

            Ignore(t => t.EhAposteriori);
        }
    }
}
