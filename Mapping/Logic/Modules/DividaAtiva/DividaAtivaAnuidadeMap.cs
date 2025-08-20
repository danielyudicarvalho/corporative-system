namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaAnuidadeMap : EntityTypeConfiguration<DividaAtivaAnuidade>
    {
        public DividaAtivaAnuidadeMap()
        {
            HasKey(t => t.DividaAtivaAnuidadeID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Ignore(x => x.ValorCorrigido);

            ToTable("DividaAtivaAnuidade", "dbo");

            HasRequired(t => t.DividaAtiva).WithMany(t => t.Anuidades).HasForeignKey(t => t.DividaAtivaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.AnuidadeProfissional).WithMany(t => t.DividasAtiva).HasForeignKey(t => t.AnuidadeProfissionalID);
            HasOptional(t => t.AnuidadeEmpresa).WithMany(t => t.DividasAtiva).HasForeignKey(t => t.AnuidadeEmpresaID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasMany(t => t.Parcelas).WithMany().Map(m =>
            {
                m.ToTable("DividaAtivaAnuidadeParcela");
                m.MapLeftKey("DividaAtivaAnuidadeID");
                m.MapRightKey("DividaAtivaParcelaRescindidaID");
            });
        }
    }
}