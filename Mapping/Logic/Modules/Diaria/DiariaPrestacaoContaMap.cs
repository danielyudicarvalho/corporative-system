namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaPrestacaoContaMap : EntityTypeConfiguration<DiariaPrestacaoConta>
    {
        public DiariaPrestacaoContaMap()
        {
            HasKey(x => x.DiariaPrestacaoContaID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaPrestacaoConta", "dbo");

            HasRequired(x => x.Solicitacao).WithMany(t => t.PrestacoesDeConta).HasForeignKey(x => x.DiariaSolicitacaoID);
            HasRequired(x => x.Protocolo).WithMany().HasForeignKey(x => x.ProtocoloID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.UsuarioConferencia).WithMany().HasForeignKey(x => x.UsuarioConferenciaID);
            HasOptional(x => x.AnaliseValida).WithMany().HasForeignKey(x => x.DiariaPrestacaoContaAnaliseValidaID);
            HasMany(t => t.AnexosRelatorioPrestacao).WithMany().Map(m =>
            {
                m.ToTable("DiariaPrestacaoContaRelatorioPrestacao");
                m.MapLeftKey("DiariaPrestacaoContaID");
                m.MapRightKey("SumarioAnexoID");
            });

            Ignore(x => x.Anexos);
        }
    }
}