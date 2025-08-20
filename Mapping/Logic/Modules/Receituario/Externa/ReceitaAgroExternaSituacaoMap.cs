using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Receituario.Externa;

namespace Mapping.Logic.Modules.Receituario.Externa
{
    public class ReceitaAgroExternaSituacaoMap : EntityTypeConfiguration<ReceitaAgroExternaSituacao>
    {
        public ReceitaAgroExternaSituacaoMap()
        {
            HasKey(x => x.ReceitaAgroExternaSituacaoID);

            ToTable("ReceitaAgroExternaSituacao", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.ReceitaAgroExterna).WithMany(x => x.SituacoesReceita)
                .HasForeignKey(x => x.ReceitaAgroExternaID);

        }
    }
}
