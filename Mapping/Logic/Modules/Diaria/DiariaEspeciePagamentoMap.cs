namespace Mapping.Logic.Modules.Diaria
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Diaria.EspeciePagamento;
    public class DiariaEspeciePagamentoMap : EntityTypeConfiguration<DiariaEspeciePagamento>
    {
        public DiariaEspeciePagamentoMap()
        {
            HasKey(x => x.DiariaEspeciePagamentoID);

            ToTable("DiariaEspeciePagamento", "dbo");

            Property(x => x.TipoBeneficiarioValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.EspecieValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            HasMany(t => t.UFs).WithMany().Map(m =>
            {
                m.ToTable("DiariaEspeciePagamentoUnidadeFederativa");
                m.MapLeftKey("DiariaEspeciePagamentoID");
                m.MapRightKey("UnidadeFederativaID");
            });
        }
    }
}
