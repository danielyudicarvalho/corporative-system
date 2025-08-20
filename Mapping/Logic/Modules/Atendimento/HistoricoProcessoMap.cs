namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class HistoricoProcessoMap : EntityTypeConfiguration<HistoricoProcesso>
    {
        public HistoricoProcessoMap()
        {
            // Primary Key
            HasKey(t => t.HistoricoProcessoID);

            // Properties            
            Property(t => t.AreaID).IsOptional();

            // Table & Column Mappings
            ToTable("HistoricoProcesso", "dbo");
            Property(t => t.HistoricoProcessoID).HasColumnName("HistoricoProcessoID");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.AreaID).HasColumnName("AreaID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");

            // Relationships 
            HasRequired(t => t.Processo).WithMany(t => t.Historico).HasForeignKey(t => t.ProcessoID);
            HasRequired(t => t.Usuario).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Camara).WithMany().HasForeignKey(t => t.AreaID);
        }
    }
}
