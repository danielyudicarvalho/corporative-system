namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ArtProcessoPessoaFisicaMap : EntityTypeConfiguration<ArtProcessoPessoaFisica>
    {
        public ArtProcessoPessoaFisicaMap()
        {
            // Primary Key
            HasKey(t => t.ArtProcessoPessoaFisicaID);

            // Properties            
            Property(t => t.ProcessoID).IsRequired();
            Property(t => t.NumeroArt).IsRequired().HasMaxLength(21);
            Property(t => t.TipoArt).IsRequired().HasMaxLength(50);
            Property(t => t.Contratante).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("ArtProcessoPessoaFisica", "dbo");
            Property(t => t.ArtProcessoPessoaFisicaID).HasColumnName("ArtProcessoPessoaFisicaID");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.NumeroArt).HasColumnName("NumeroArt");
            Property(t => t.TipoArt).HasColumnName("TipoArt");
            Property(t => t.Contratante).HasColumnName("Contratante");
            Property(t => t.ArtID).HasColumnName("ArtID");
            Property(t => t.SolicitacaoItemArtID).HasColumnName("SolicitacaoItemArtID");
            Property(t => t.ArtProcessoPessoaFisicaAnteriorID).HasColumnName("ArtProcessoPessoaFisicaAnteriorID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            // Relationships
            HasRequired(t => t.ProcessoPessoaFisica).WithMany(t => t.Arts).HasForeignKey(d => d.ProcessoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(x => x.Art).WithMany(x => x.ArtProcessoPessoaFisica).HasForeignKey(x => x.ArtID);
            HasOptional(x => x.SolicitacaoItemArt).WithMany().HasForeignKey(x => x.SolicitacaoItemArtID);
            HasOptional(x => x.ArtProcessoPessoaFisicaAnterior).WithMany().HasForeignKey(x => x.ArtProcessoPessoaFisicaAnteriorID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(t => t.ArtSistemaLegado);
        }
    }
}
