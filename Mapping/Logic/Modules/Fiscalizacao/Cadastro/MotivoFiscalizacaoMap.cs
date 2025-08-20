namespace Mapping.Logic.Modules.Fiscalizacao.Cadastro
{
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class MotivoFiscalizacaoMap : EntityTypeConfiguration<MotivoFiscalizacao>
    {
        public MotivoFiscalizacaoMap()
        {
            // Primary Key
            HasKey(t => t.MotivoFiscalizacaoID);
            Property(t => t.TipoMotivoFiscalizacaoValorID).IsRequired();
            Property(t => t.Descricao).IsRequired().HasMaxLength(200);            
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            
            ToTable("MotivoFiscalizacao");
            Property(t => t.MotivoFiscalizacaoID).HasColumnName("MotivoFiscalizacaoID");
            Property(t => t.TipoMotivoFiscalizacaoValorID).HasColumnName("TipoMotivoFiscalizacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.TipoLocalObraServico).HasColumnName("TipoLocalObraServico");

            HasRequired(x => x.TipoRestricao).WithMany().HasForeignKey(x => x.TipoRestricaoValorID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}