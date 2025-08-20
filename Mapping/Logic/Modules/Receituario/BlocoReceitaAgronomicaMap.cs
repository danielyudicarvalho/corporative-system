namespace Mapping.Logic.Modules.Receituario
{
    using Domain.Logic.Entities.Receituario;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class BlocoReceitaAgronomicaMap : EntityTypeConfiguration<BlocoReceitaAgronomica>
    {
        public BlocoReceitaAgronomicaMap()
        {
            HasKey(t => t.BlocoReceitaAgronomicaID);

            // Properties       
            Property(t => t.CpfProfissional).HasMaxLength(14);
            Property(t => t.NomeProfissional).HasMaxLength(200);
            Property(t => t.NumeroRegistroVisto).HasMaxLength(50);
            Property(t => t.NumeroArt).HasMaxLength(13);

            // Table & Column Mappings
            ToTable("BlocoReceitaAgronomica");
            Property(t => t.BlocoReceitaAgronomicaID).HasColumnName("BlocoReceitaAgronomicaID");
            Property(t => t.ProfissionalID).HasColumnName("ProfissionalID");
            Property(t => t.CpfProfissional).HasColumnName("CpfProfissional");
            Property(t => t.NomeProfissional).HasColumnName("NomeProfissional");
            Property(t => t.NumeroRegistroVisto).HasColumnName("NumeroRegistroVisto");
            Property(t => t.NumeroArt).HasColumnName("NumeroArt");
            Property(t => t.PeriodoEmissao).HasColumnName("PeriodoEmissao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            HasRequired(t => t.ProfissionalSistema).WithMany().HasForeignKey(t => t.ProfissionalID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Art).WithMany(t => t.BlocosReceitaAgronomica).HasForeignKey(t => t.ArtID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}
