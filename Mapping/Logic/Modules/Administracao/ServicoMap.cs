namespace Mapping.Logic.Modules.Administracao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Administracao;

    public class ServicoMap : EntityTypeConfiguration<Servico>
    {
        public ServicoMap()
        {
            // Primary Key
            HasKey(t => t.ServicoID);

            // Properties
            Property(t => t.Descricao).IsRequired().HasMaxLength(156);

            // Table & Column Mappings
            ToTable("Servico", "dbo");

            Property(t => t.TipoPessoaValorID).HasColumnName("TipoPessoaValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Relationships
            HasRequired(t => t.Area).WithMany(t => t.Servicos).HasForeignKey(d => d.AreaID);
            HasMany(t => t.AreasPermitidas).WithMany(t => t.ServicosPermitidos).Map(m =>
            {
                m.ToTable("ServicoAreaPermissao");
                m.MapLeftKey("ServicoID");
                m.MapRightKey("AreaID");
            });
            HasMany(t => t.UsuariosPermitidos).WithMany(t => t.ServicosPermitidos).Map(m =>
            {
                m.ToTable("ServicoUsuarioPermissao");
                m.MapLeftKey("ServicoID");
                m.MapRightKey("UsuarioID");
            });

            Ignore(x => x.ManifestoTiposAtivos);

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
