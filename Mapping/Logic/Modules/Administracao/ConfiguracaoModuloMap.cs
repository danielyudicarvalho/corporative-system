namespace Mapping.Logic.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class ConfiguracaoModuloMap : EntityTypeConfiguration<ConfiguracaoModulo>
    {
        public ConfiguracaoModuloMap()
        {
            HasKey(t => t.ConfiguracaoModuloID);

            Property(t => t.TipoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ConfiguracaoModulo", "dbo");


            HasMany(t => t.MotivosDiaria)
                .WithMany(t => t.Configuracoes)
                .Map(m =>
            {
                m.ToTable("ConfiguracaoModuloDiariaMotivo");
                m.MapLeftKey("ConfiguracaoModuloID");
                m.MapRightKey("DiariaMotivoID");
            });


            HasRequired(x => x.Modulo).WithMany().HasForeignKey(x => x.ModuloID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}