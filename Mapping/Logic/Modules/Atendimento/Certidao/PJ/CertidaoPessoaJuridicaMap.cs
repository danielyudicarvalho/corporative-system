namespace Mapping.Logic.Modules.Atendimento.Certidao.PJ
{
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class CertidaoPessoaJuridicaMap : EntityTypeConfiguration<CertidaoPessoaJuridica>
    {
        public CertidaoPessoaJuridicaMap()
        {
            HasKey(t => t.CertidaoPessoaJuridicaID);

            Property(t => t.RazaoSocial).IsRequired().HasMaxLength(200);
            Property(t => t.ObjetoSocial).HasColumnName("OjetoSocial").IsRequired();
            Property(t => t.Endereco).IsRequired().HasMaxLength(256);
            Property(t => t.Cep).IsRequired().HasMaxLength(8);
            Property(t => t.NaturezaJuridica).IsRequired().HasMaxLength(100);
            Property(t => t.Restricao).IsOptional();
            Property(t => t.ProfissionalEmOutraEmpresa).IsOptional().HasMaxLength(200);
            Property(t => t.TipoCertidaoPJValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("CertidaoPessoaJuridica", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.EmpresaSistema).WithMany(t => t.Certidoes).HasForeignKey(x => x.EmpresaPessoaID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(t => t.Contraprova).WithMany().HasForeignKey(t => t.ContraprovaCertidaoPessoaJuridicaID);
            HasOptional(t => t.Processo).WithMany(t=>t.CertidoesPJ).HasForeignKey(t => t.ProcessoID);

            Ignore(x => x.NumeroProtocolo);
        }
    }
}