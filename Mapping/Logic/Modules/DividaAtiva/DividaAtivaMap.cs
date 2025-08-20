namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaMap : EntityTypeConfiguration<DividaAtiva>
    {
        public DividaAtivaMap()
        {
            HasKey(t => t.DividaAtivaID);

            Property(t => t.TipoProcessoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.FaseValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtiva", "dbo");

            HasRequired(t => t.ProcessoAdministrativo).WithMany(t => t.DividasAtiva).HasForeignKey(t => t.ProcessoAdministrativoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.DividaAtivaCobrancaValida).WithMany().HasForeignKey(t => t.DividaAtivaCobrancaValidaID);
            HasOptional(t => t.ProcessoAutoInfracao).WithMany(t => t.DividasAtiva).HasForeignKey(t => t.ProcessoAutoInfracaoID);
            HasOptional(t => t.AnuidadeCobranca).WithMany(t => t.DividasAtiva).HasForeignKey(t => t.AnuidadeCobrancaID);
            HasOptional(t => t.ProcessoMotivo).WithMany().HasForeignKey(t => t.ProcessoMotivoID);
            HasOptional(t => t.UltimoPasso).WithMany().HasForeignKey(t => t.UltimaDividaAtivaAtualizacaoPassoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasMany(t => t.Cobrancas).WithMany(j => j.Dividas).Map(m =>
            {
                m.ToTable("DividaAtivaCobrancaMovimento");
                m.MapLeftKey("DividaAtivaID");
                m.MapRightKey("DividaAtivaCobrancaID");
            });

            Ignore(x => x.Descricao);
        }
    }
}