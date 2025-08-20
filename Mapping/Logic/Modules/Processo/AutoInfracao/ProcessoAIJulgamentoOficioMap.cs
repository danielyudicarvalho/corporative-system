namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIJulgamentoOficioMap : EntityTypeConfiguration<ProcessoAIJulgamentoOficio>
    {
        public ProcessoAIJulgamentoOficioMap()
        {
            HasKey(t => t.ProcessoAIJulgamentoOficioID);

            Property(t => t.TipoAssinaturaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAIJulgamentoOficio", "dbo");

            HasRequired(t => t.ProcessoAIJulgamento).WithMany(t => t.Oficios).HasForeignKey(t => t.ProcessoAIJulgamentoID);
            HasRequired(t => t.ProcessoAdmDocumento).WithMany(t => t.OficiosProcessoAI).HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Protocolo).WithMany().HasForeignKey(t => t.ProtocoloID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.UsuarioDeveAssinar).WithMany().HasForeignKey(t => t.UsuarioDeveAssinarID);
        }
    }
}