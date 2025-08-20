using Domain.Logic.Entities.Atendimento.Certidao.PJ.CAO;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapping.Logic.Modules.Atendimento.Certidao.PJ
{
    public class CertidaoAcervoOperacionalContratanteAtividadeMap : EntityTypeConfiguration<CertidaoAcervoOperacionalContratanteAtividade>
    {
        public CertidaoAcervoOperacionalContratanteAtividadeMap()
        {
            HasKey(x => x.CertidaoAcervoOperacionalContratanteAtividadeID);

            ToTable("CertidaoAcervoOperacionalContratanteAtividade", "dbo");


            HasRequired(t => t.CertidaoAcervoOperacionalContratante).WithMany(t => t.Atividades).HasForeignKey(x => x.CertidaoAcervoOperacionalContratanteID);

            Ignore(t => t.AtividadeTecnica);
        }
    }
}
