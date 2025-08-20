namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AreaResponsavelProcessoMap : EntityTypeConfiguration<AreaResponsavelProcesso>
    {
        public AreaResponsavelProcessoMap()
        {
            // Primary Key
            HasKey(t => t.AreaResponsavelProcessoID);

            // Properties
            Property(t => t.ProcessoID).IsRequired();
            Property(t => t.AreaID).IsRequired();
            Property(t => t.SituacaoValorID);
            Property(t => t.Relato).HasMaxLength(500);
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("AreaResponsavelProcesso", "dbo");
            Property(t => t.AreaResponsavelProcessoID).HasColumnName("AreaResponsavelProcessoID");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.AreaID).HasColumnName("AreaID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Relato).HasColumnName("Relato");
            Property(t => t.TituloProfissionalID).HasColumnName("TituloProfissionalID");
            Property(t => t.AreaResponsavelProcessoPaiID).HasColumnName("AreaResponsavelProcessoPaiID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships
            HasRequired(t => t.Processo).WithMany(x => x.AreasResponsaveis).HasForeignKey(x => x.ProcessoID);
            HasRequired(t => t.Area).WithMany().HasForeignKey(x => x.AreaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(t => t.TituloProfissional).WithMany().HasForeignKey(x => x.TituloProfissionalID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(t => t.AreaResponsavelProcessoPai).WithMany().HasForeignKey(x => x.AreaResponsavelProcessoPaiID);
        }
    }
}