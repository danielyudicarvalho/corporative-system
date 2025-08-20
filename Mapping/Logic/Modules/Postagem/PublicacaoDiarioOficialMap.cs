using Domain.Logic.Entities.Postagem;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapping.Logic.Modules.Postagem
{
    public class PublicacaoDiarioOficialMap : EntityTypeConfiguration<PublicacaoDiarioOficial>
    {
        public PublicacaoDiarioOficialMap()
        {
            HasKey(t => t.PublicacaoDiarioOficialID);


            ToTable("PublicacaoDiarioOficial", "dbo");

            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t=>t.UsuarioCadastroID);
            HasOptional(x => x.SumarioAnexo).WithMany().HasForeignKey(x => x.SumarioAnexoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
