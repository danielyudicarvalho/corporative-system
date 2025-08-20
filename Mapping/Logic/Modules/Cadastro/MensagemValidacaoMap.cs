using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro;

namespace Mapping.Logic.Modules.Cadastro
{
    public class MensagemValidacaoMap : EntityTypeConfiguration<MensagemValidacao>
    {
        public MensagemValidacaoMap()
        {
            HasKey(x => x.MensagemValidacaoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.GrupoMensagemValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("MensagemValidacao", "dbo");
        }
    }
}
