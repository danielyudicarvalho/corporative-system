using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Atendimento.Certidao.PJ;

namespace Mapping.Logic.Modules.Atendimento.Certidao.PJ
{
    public class CertidaoPessoaJuridicaComponenteEmpresaMap : EntityTypeConfiguration<CertidaoPessoaJuridicaComponenteEmpresa>
    {
        public CertidaoPessoaJuridicaComponenteEmpresaMap()
        {
            // Primary Key
            HasKey(t => t.ComponenteID);

            // Properties
            Property(t => t.CertidaoPessoaJuridicaID).IsRequired();
            Property(t => t.Nome).IsRequired().HasMaxLength(200);
            Property(t => t.CpfCnpj).IsRequired().HasMaxLength(14);
            Property(t => t.Formacao).IsOptional().HasMaxLength(500);
            Property(t => t.QualificaoPJID).IsOptional();
            Property(t => t.QuantidadeCotas).IsRequired();


            // Table & Column Mappings
            ToTable("CertidaoPessoaJuridicaComponenteEmpresa", "dbo");
            Property(t => t.ComponenteID).HasColumnName("ComponenteID");
            Property(t => t.CertidaoPessoaJuridicaID).HasColumnName("CertidaoPessoaJuridicaID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.CpfCnpj).HasColumnName("CpfCnpj");
            Property(t => t.Formacao).HasColumnName("Formacao");
            Property(t => t.QualificaoPJID).HasColumnName("QualificaoPJID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.QuantidadeCotas).HasColumnName("QuantidadeCotas");

            // Relationships
            HasRequired(x => x.CertidaoPessoaJuridica).WithMany(u => u.ComponentesEmpresa).HasForeignKey(x => x.CertidaoPessoaJuridicaID);
        }
    }
}
