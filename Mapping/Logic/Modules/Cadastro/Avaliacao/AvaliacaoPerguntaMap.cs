using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.Avaliacao;

namespace Mapping.Logic.Modules.Cadastro.Avaliacao
{
    public class AvaliacaoPerguntaMap :  EntityTypeConfiguration<AvaliacaoPergunta>
    {
        public AvaliacaoPerguntaMap()
        {
            HasKey(x => new{ x.AvaliacaoID,x.PerguntaID});
            Property(t => t.TipoCompetenciaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AvaliacaoPergunta", "dbo");

            HasRequired(x => x.Avaliacao).WithMany(x=>x.AvaliacaoPerguntas).HasForeignKey(x => x.AvaliacaoID);
            HasRequired(x => x.Pergunta).WithMany(x => x.Avaliacaos).HasForeignKey(x => x.PerguntaID);
        }
    }
}
