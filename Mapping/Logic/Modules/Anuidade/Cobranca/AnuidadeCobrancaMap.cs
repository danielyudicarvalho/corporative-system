namespace Mapping.Logic.Modules.Anuidade.Cobranca
{
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AnuidadeCobrancaMap : EntityTypeConfiguration<AnuidadeCobranca>
    {
        public AnuidadeCobrancaMap()
        {
            HasKey(t => t.AnuidadeCobrancaID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NovaAcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AnuidadeCobranca", "dbo");

            HasRequired(t => t.ProcessoAdministrativo).WithMany().HasForeignKey(t => t.ProcessoAdministrativoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UltimaAnuidadeCobrancaNotificacao).WithMany().HasForeignKey(t => t.UltimaAnuidadeCobrancaNotificacaoID);
            HasOptional(t => t.UltimaAnuidadeCobrancaDespacho).WithMany().HasForeignKey(t => t.UltimaAnuidadeCobrancaDespachoID);
            HasOptional(t => t.ProfissionalSistema).WithMany(t => t.AnuidadeCobrancas).HasForeignKey(t => t.ProfissionalSistemaID);
            HasOptional(t => t.EmpresaSistema).WithMany(t => t.AnuidadeCobrancas).HasForeignKey(t => t.EmpresaSistemaID);
            HasOptional(t => t.ProcessoMotivo).WithMany().HasForeignKey(t => t.ProcessoMotivoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}