namespace Mapping.Logic.Modules.Autenticacao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Autenticacao;
    public class GrupoAcessoMap : EntityTypeConfiguration<GrupoAcesso>
    {
        public GrupoAcessoMap()
        {
            // Primary Key
            this.HasKey(t => t.GrupoAcessoID);

            // Properties
            this.Property(t => t.Nome)
                .IsRequired()
                .HasMaxLength(200);

            // Table & Column Mappings
            this.ToTable("GrupoAcesso");
            this.Property(t => t.GrupoAcessoID).HasColumnName("GrupoAcessoID");
            this.Property(t => t.PessoaJuridicaID).HasColumnName("PessoaJuridicaID");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            this.Property(t => t.SituacaoID).HasColumnName("SituacaoID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.Nome).HasColumnName("Nome");
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            this.Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships
            this.HasOptional(t => t.PessoaJuridica)
                .WithMany(t=>t.GrupoAcessos)
                .HasForeignKey(d => d.PessoaJuridicaID);
           

        }
    }
}
