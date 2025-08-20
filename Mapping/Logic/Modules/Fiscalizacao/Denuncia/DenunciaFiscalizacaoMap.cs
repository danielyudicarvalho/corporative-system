namespace Mapping.Logic.Modules.Fiscalizacao.Denuncia
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using System.ComponentModel.DataAnnotations.Schema;

    public class DenunciaFiscalizacaoMap : EntityTypeConfiguration<DenunciaFiscalizacao>
    {
        public DenunciaFiscalizacaoMap()
        {
            HasKey(t => t.DenunciaFiscalizacaoID);
            Property(t => t.CPFDenunciante).HasMaxLength(11).IsOptional();
            Property(t => t.NomeDenunciante).HasMaxLength(100).IsOptional();
            Property(t => t.EmailDenunciante).HasMaxLength(100).IsOptional();
            Property(t => t.JustificativaIndeferimento).HasMaxLength(500).IsOptional();
            Property(t => t.Deferiu).IsOptional();

            ToTable("DenunciaFiscalizacao", "dbo");
            Property(t => t.DenunciaFiscalizacaoID).HasColumnName("DenunciaFiscalizacaoID");
            Property(t => t.ProtocoloID).HasColumnName("ProtocoloID");
            Property(t => t.CPFDenunciante).HasColumnName("CPFDenunciante");
            Property(t => t.NomeDenunciante).HasColumnName("NomeDenunciante");
            Property(t => t.EmailDenunciante).HasColumnName("EmailDenunciante");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.FiscalPessoaID).HasColumnName("FiscalPessoaID");
            Property(t => t.DenunciantePessoaID).HasColumnName("DenunciantePessoaID");
            Property(t => t.EnderecoFiscalizacaoID).HasColumnName("EnderecoFiscalizacaoID");
            Property(t => t.Deferiu).HasColumnName("Deferiu");
            Property(t => t.DataDeferimentoIndeferimento).HasColumnName("DataDeferimentoIndeferimento");
            Property(t => t.JustificativaIndeferimento).HasColumnName("JustificativaIndeferimento");
            Property(t => t.Anonima).HasColumnName("Anonima");
            Property(t => t.MotivoFiscalizacaoIndeferimentoID).HasColumnName("MotivoFiscalizacaoIndeferimentoID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            HasRequired(x => x.Protocolo).WithMany().HasForeignKey(x => x.ProtocoloID);
            HasRequired(x => x.EnderecoLocalDenuncia).WithMany().HasForeignKey(x => x.EnderecoFiscalizacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Denunciante).WithMany().HasForeignKey(x => x.DenunciantePessoaID);
            HasOptional(x => x.Fiscal).WithMany(x => x.Denuncias).HasForeignKey(x => x.FiscalPessoaID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.MotivoFiscalizacaoIndeferimento).WithMany().HasForeignKey(x => x.MotivoFiscalizacaoIndeferimentoID);

            Ignore(x => x.Anexos);
        }
    }
}
