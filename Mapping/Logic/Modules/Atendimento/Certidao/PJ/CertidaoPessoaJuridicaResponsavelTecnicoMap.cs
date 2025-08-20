using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Atendimento.Certidao.PJ;

namespace Mapping.Logic.Modules.Atendimento.Certidao.PJ
{
    public class CertidaoPessoaJuridicaResponsavelTecnicoMap : EntityTypeConfiguration<CertidaoPessoaJuridicaResponsavelTecnico>
    {
        public CertidaoPessoaJuridicaResponsavelTecnicoMap()
        {

            HasKey(x => x.CertidaoPessoaJuridicaResponsavelTecnicoID);

            ToTable("CertidaoPessoaJuridicaResponsavelTecnico", "dbo");

            Property(x => x.NumeroRegistro).HasMaxLength(25);
            Property(x => x.Nome).HasMaxLength(200);

            HasRequired(x => x.Profissional).WithMany().HasForeignKey(x => x.ProfissionalPessoaID);
            HasRequired(x => x.Certidao).WithMany(x => x.QuadroTecnico).HasForeignKey(x => x.CertidaoPessoaJuridicaID);

            HasMany(t => t.Titulos).WithMany(t => t.ResponsavelCertidaoPJ).Map(m =>
            {
                m.ToTable("CertidaoPessoaJuridicaResponsavelTecnicoTitulo");
                m.MapLeftKey("CertidaoPessoaJuridicaResponsavelTecnicoID");
                m.MapRightKey("ProfissionalTituloID");
            });
        }
    }
}
