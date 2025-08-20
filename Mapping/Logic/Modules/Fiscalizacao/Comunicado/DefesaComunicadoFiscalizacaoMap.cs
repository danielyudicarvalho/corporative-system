namespace Mapping.Logic.Modules.Fiscalizacao.Comunicado
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;

    public class DefesaComunicadoFiscalizacaoMap : EntityTypeConfiguration<DefesaComunicadoFiscalizacao>
    {
        public DefesaComunicadoFiscalizacaoMap()
        {
            // Primary Key
            HasKey(t => t.DefesaComunicadoFiscalizacaoID);

            // Table & Column Mappings
            ToTable("DefesaComunicadoFiscalizacao");
            Property(t => t.DefesaComunicadoFiscalizacaoID).HasColumnName("DefesaComunicadoFiscalizacaoID");
            Property(t => t.ComunicadoFiscalizacaoID).HasColumnName("ComunicadoFiscalizacaoID");
            Property(t => t.DefesaRecursoID).HasColumnName("DefesaRecursoID");
            Property(t => t.SituacaoDefesaValorID).HasColumnName("SituacaoDefesaValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Prazo).HasColumnName("Prazo");
            Property(t => t.JustificativaIndeferimento).HasColumnName("JustificativaIndeferimento");
            Property(t => t.DataAnalise).HasColumnName("DataAnalise");
            Property(t => t.UsuarioAnaliseID).HasColumnName("UsuarioAnaliseID");
            Property(t => t.MotivoFiscalizacaoID).HasColumnName("MotivoFiscalizacaoID");

            HasRequired(t => t.ComunicadoFiscalizacao).WithMany(t => t.Defesas).HasForeignKey(t => t.ComunicadoFiscalizacaoID);
            HasRequired(t => t.DefesaRecurso).WithMany(t => t.DefesasComunicados).HasForeignKey(t => t.DefesaRecursoID);
            HasOptional(t => t.UsuarioAnalise).WithMany().HasForeignKey(t => t.UsuarioAnaliseID);
            HasOptional(t => t.MotivoFiscalizacao).WithMany().HasForeignKey(t => t.MotivoFiscalizacaoID);

            Ignore(t => t.Anexos);
        }
    }
}