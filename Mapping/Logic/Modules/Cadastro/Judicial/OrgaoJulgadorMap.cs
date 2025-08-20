using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.Judicial;

namespace Mapping.Logic.Modules.Cadastro.Judicial
{
    public class OrgaoJulgadorMap : EntityTypeConfiguration<OrgaoJulgador>
    {
        public OrgaoJulgadorMap()
        {
            ToTable("OrgaoJulgador", "dbo");

            HasKey(x => x.OrgaoJulgadorID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.Descricao).HasMaxLength(200).IsRequired();

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x=>x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
