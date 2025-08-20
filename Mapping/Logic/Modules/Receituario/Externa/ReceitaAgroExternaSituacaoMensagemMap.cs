using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Receituario.Externa;

namespace Mapping.Logic.Modules.Receituario.Externa
{
    public class ReceitaAgroExternaSituacaoMensagemMap : EntityTypeConfiguration<ReceitaAgroExternaSituacaoMensagem>
    {
        public ReceitaAgroExternaSituacaoMensagemMap()
        {
            HasKey(x => x.ReceitaAgroExternaSituacaoMensagemID);

            ToTable("ReceitaAgroExternaSituacaoMensagem", "dbo");


            HasRequired(x => x.MensagemValidacao).WithMany().HasForeignKey(x=>x.MensagemValidacaoID);
            HasRequired(x => x.SituacaoReceita).WithMany(x => x.Mensagens)
                .HasForeignKey(x => x.ReceitaAgroExternaSituacaoID);

            HasOptional(x => x.RecomendacaoTecnica).WithMany(x=>x.Mensagens)
                .HasForeignKey(x => x.ReceitaAgroExternaRecomendacaoTecnicaID);
        }
    }
}
