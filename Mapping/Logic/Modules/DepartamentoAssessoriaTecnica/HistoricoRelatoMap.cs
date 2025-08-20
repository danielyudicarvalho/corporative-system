namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class HistoricoRelatoMap : EntityTypeConfiguration<HistoricoRelato>
    {
        public HistoricoRelatoMap()
        {
            HasKey(t => t.HistoricoRelatoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("HistoricoRelato", "dbo");

            HasRequired(t => t.AreaResponsavelProcesso).WithMany(t => t.Historico).HasForeignKey(t => t.AreaResponsavelProcessoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Relato).WithMany(t => t.Historicos).HasForeignKey(t => t.RelatoID);
            HasOptional(t => t.DiligenciaRelato).WithMany().HasForeignKey(t => t.DiligenciaRelatoID);
            HasOptional(t => t.AprovacaoAdReferendum).WithMany().HasForeignKey(t => t.AprovacaoAdReferendumID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.HistoricoRelatoAnterior).WithMany().HasForeignKey(t => t.HistoricoRelatoAnteriorID);
            HasOptional(t => t.HistoricoRelatoProximo).WithMany().HasForeignKey(t => t.HistoricoRelatoProximoID);
            HasOptional(t => t.RespostaRelatoCamara).WithMany().HasForeignKey(t => t.RespostaRelatoCamaraID);
            HasOptional(t => t.RespostaRelatoPlenario).WithMany().HasForeignKey(t => t.RespostaRelatoPlenarioID);
            HasOptional(t => t.ConselheiroRelator).WithMany(t => t.HistoricoRelatosAguardandoValidacao).HasForeignKey(x => x.ProfissionalSistemaConselheiroRelatorID);
        }
    }
}