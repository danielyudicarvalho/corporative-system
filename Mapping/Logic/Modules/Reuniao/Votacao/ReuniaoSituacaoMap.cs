namespace Mapping.Logic.Modules.Reuniao.Votacao
{
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReuniaoSituacaoMap : EntityTypeConfiguration<ReuniaoSituacao>
    {
        public ReuniaoSituacaoMap()
        {
            HasKey(t => t.ReuniaoSituacaoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReuniaoSituacao", "dbo");

            HasRequired(t => t.Reuniao).WithMany(t => t.Situacoes).HasForeignKey(t => t.ReuniaoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}