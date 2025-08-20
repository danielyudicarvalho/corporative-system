namespace Mapping.Logic.Modules.Reuniao.Votacao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Reuniao.Votacao;
    public class ReuniaoVotacaoItemMap : EntityTypeConfiguration<ReuniaoVotacaoItem>
    {
        public ReuniaoVotacaoItemMap()
        {
            HasKey(x => x.ReuniaoVotacaoItemID);

            ToTable("ReuniaoVotacaoItem", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Votacao).WithMany(x => x.ItensVotacao).HasForeignKey(x => x.ReuniaoVotacaoID);
            HasRequired(x => x.Item).WithMany(x => x.Votacoes).HasForeignKey(x => x.ReuniaoItemID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
