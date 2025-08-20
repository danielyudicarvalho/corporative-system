namespace Mapping.Logic.Modules.Anuidade.Cobranca
{
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AnuidadeCobrancaHistoricoMap : EntityTypeConfiguration<AnuidadeCobrancaHistorico>
    {
        public AnuidadeCobrancaHistoricoMap()
        {
            HasKey(t => t.AnuidadeCobrancaHistoricoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AnuidadeCobrancaHistorico", "dbo");

            HasRequired(t => t.AnuidadeCobranca).WithMany(t => t.Historicos).HasForeignKey(t => t.AnuidadeCobrancaID);
            HasRequired(t => t.Usuario).WithMany().HasForeignKey(t => t.UsuarioID);
            HasOptional(t => t.ProcessoMotivo).WithMany().HasForeignKey(t => t.ProcessoMotivoID);
            HasOptional(t => t.UltimaAnuidadeCobrancaDocumento).WithMany().HasForeignKey(t => t.UltimaAnuidadeCobrancaDocumentoID);
        }
    }
}