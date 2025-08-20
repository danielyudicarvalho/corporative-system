using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Atendimento.Certidao.PJ;

namespace Mapping.Logic.Modules.Atendimento.Certidao.PJ
{
    public class CertidaoPessoaJuridicaAtividadeEconomicaMap : EntityTypeConfiguration<CertidaoPessoaJuridicaAtividadeEconomica>
    {
        public CertidaoPessoaJuridicaAtividadeEconomicaMap()
        {
            // Primary Key
            HasKey(t => t.AtividadeEconomicaID);

            // Properties
            Property(t => t.CertidaoPessoaJuridicaID).IsRequired();
            Property(t => t.CnaeID).IsRequired();
            Property(t => t.AtividadePrimaria).IsRequired();

            // Table & Column Mappings
            ToTable("CertidaoPessoaJuridicaAtividadeEconomica", "dbo");
            Property(t => t.AtividadeEconomicaID).HasColumnName("AtividadeEconomicaID");
            Property(t => t.CertidaoPessoaJuridicaID).HasColumnName("CertidaoPessoaJuridicaID");
            Property(t => t.CnaeID).HasColumnName("CnaeID");
            Property(t => t.AtividadePrimaria).HasColumnName("AtividadePrimaria");
            

            // Relationships
            HasRequired(t => t.Cnae).WithMany().HasForeignKey(x => x.CnaeID);
            HasRequired(x => x.CertidaoPessoaJuridica).WithMany(u=>u.AtividadesEconomicas).HasForeignKey(x => x.CertidaoPessoaJuridicaID);

        }
    }
}
