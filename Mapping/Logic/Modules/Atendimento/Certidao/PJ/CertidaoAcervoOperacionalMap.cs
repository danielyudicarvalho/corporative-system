using Domain.Logic.Entities.Atendimento.Certidao.PJ.CAO;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapping.Logic.Modules.Atendimento.Certidao.PJ
{
    public class CertidaoAcervoOperacionalMap : EntityTypeConfiguration<CertidaoAcervoOperacional>
    {
        public CertidaoAcervoOperacionalMap()
        {
            HasKey(x => x.CertidaoAcervoOperacionalID);
            ToTable("CertidaoAcervoOperacional", "dbo");


            HasOptional(t => t.Art).WithMany().HasForeignKey(x => x.ArtID);
            HasRequired(x => x.CertidaoPessoaJuridica).WithMany(u => u.Caos).HasForeignKey(x => x.CertidaoPessoaJuridicaID);
            HasOptional(x => x.EmpresaContratada).WithMany().HasForeignKey(x => x.EmpresaContratadaID);
            HasOptional(x => x.ProfissionalSistema).WithMany().HasForeignKey(x => x.ProfissionalPessoaID);
        }
    }
}
