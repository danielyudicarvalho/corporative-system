using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Atendimento.Certidao.PJ;

namespace Mapping.Logic.Modules.Atendimento.Certidao.PJ
{
    public class CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresaMap: EntityTypeConfiguration<CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa>
    {
        public CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresaMap()
        {
            HasKey(x => x.CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresaID);

            ToTable("CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa", "dbo");

            HasRequired(t => t.CertidaoResponsavelTecnico).WithMany(t=>t.TecnicoEmOutrasEmpresa).HasForeignKey(t => t.CertidaoPessoaJuridicaResponsavelTecnicoID);
            HasRequired(t => t.QuadroTecnico).WithMany().HasForeignKey(t => t.QuadroTecnicoID);
        }
    }
}
