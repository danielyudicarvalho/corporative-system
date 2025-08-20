namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Data.Entity.ModelConfiguration;

    public class VotacaoProcessoMap : EntityTypeConfiguration<VotacaoProcesso>
    {
        public VotacaoProcessoMap()
        {
            // Primary Key
            HasKey(x => x.VotacaoProcessoID);
            // Properties            
            Property(t => t.ProcessoID).IsRequired();
            Property(t => t.AreaResponsavelProcessoID).IsRequired();

            // Table & Column Mappings
            ToTable("VotacaoProcesso", "dbo");
            Property(t => t.VotacaoProcessoID).HasColumnName("VotacaoProcessoID");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.AreaResponsavelProcessoID).HasColumnName("AreaResponsavelProcessoID");
            Property(t => t.TituloProfissionalID).HasColumnName("TituloProfissionalID");
            Property(t => t.ArtID).HasColumnName("ArtID");
            Property(t => t.NumeroArt).HasColumnName("NumeroArt");
            Property(t => t.ProfissionalID).HasColumnName("ProfissionalID");
            Property(t => t.EmpresaSistemaID).HasColumnName("EmpresaSistemaID");
            Property(t => t.DeferiuAdReferendum).HasColumnName("DeferiuAdReferendum");
            Property(t => t.DataAdReferendum).HasColumnName("DataAdReferendum");
            Property(t => t.DeferiuCamara).HasColumnName("DeferiuCamara");
            Property(t => t.DataCamara).HasColumnName("DataCamara");
            Property(t => t.DeferiuPlenario).HasColumnName("DeferiuPlenario");
            Property(t => t.DataPlenario).HasColumnName("DataPlenario");
            Property(t => t.ExecutouRotina).HasColumnName("ExecutouRotina");
            Property(t => t.DataExecucao).HasColumnName("DataExecucao");

            // Relationships
            HasRequired(x => x.Processo).WithMany(x => x.VotacoesProcesso).HasForeignKey(x => x.ProcessoID);
            HasRequired(x => x.AreaResponsavelProcesso).WithMany(x => x.VotacoesArea).HasForeignKey(x => x.AreaResponsavelProcessoID);
            HasOptional(x => x.TituloProfissional).WithMany().HasForeignKey(x => x.TituloProfissionalID);
            HasOptional(x => x.Art).WithMany().HasForeignKey(x => x.ArtID);
            HasOptional(x => x.ProfissionalSistema).WithMany().HasForeignKey(x => x.ProfissionalID);
            HasOptional(x => x.EmpresaSistema).WithMany().HasForeignKey(x => x.EmpresaSistemaID);
        }
    }
}
