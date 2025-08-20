namespace Mapping.Logic.Modules.Atendimento.Certidao.PF
{
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class CertidaoPessoaFisicaMap : EntityTypeConfiguration<CertidaoPessoaFisica>
    {
        public CertidaoPessoaFisicaMap()
        {
            HasKey(t => t.CertidaoPessoaFisicaID);

            Property(t => t.Nome).IsRequired().HasMaxLength(200);
            Property(t => t.RG).IsRequired().HasMaxLength(30);
            Property(t => t.Titulo).IsRequired().HasMaxLength(256);
            Property(t => t.Endereco).IsRequired().HasMaxLength(256);
            Property(t => t.InformacoesComplementares).IsOptional().HasMaxLength(5000);
            Property(t => t.NumeroRegistro).IsRequired().HasMaxLength(20);
            Property(t => t.NumeroVisto).IsOptional().HasMaxLength(20);
            Property(t => t.RegistroNacionalProfissional).IsOptional().HasMaxLength(20);
            Property(t => t.UFRegistroValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UFRgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoCertidaoPFValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("CertidaoPessoaFisica", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.ProfissionalSistema).WithMany(t => t.Certidoes).HasForeignKey(x => x.ProfissionalPessoaID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.UsuarioEnvio).WithMany().HasForeignKey(x => x.UsuarioEnvioID);
            HasOptional(x => x.Processo).WithMany(t => t.CertidoesPF).HasForeignKey(x => x.ProcessoID);
            HasOptional(x => x.CertidaoPessoaFisicaContraprova).WithMany().HasForeignKey(x => x.ContraprovaCertidaoPessoaFisicaID);

            HasOptional(x => x.CertidaoPessoaFisicaSubstituida).WithMany(c => c.CertidoesSubstitutas).HasForeignKey(x => x.CertidaoPessoaFisicaSubstituidaID);


            HasMany(t => t.DocumentosAtestado).WithMany().Map(m =>
            {
                m.ToTable("CertidaoPessoaFisicaProcessoAdmDocumento");
                m.MapLeftKey("CertidaoPessoaFisicaID");
                m.MapRightKey("ProcessoAdmDocumentoID");
            });
        }
    }
}