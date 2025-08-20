namespace Mapping.Logic.Modules.Reuniao.Votacao
{
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class ReuniaoVotacaoMap : EntityTypeConfiguration<ReuniaoVotacao>
    {
        public ReuniaoVotacaoMap()
        {
            HasKey(x => x.ReuniaoVotacaoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReuniaoVotacao", "dbo");

            HasRequired(x => x.Reuniao).WithMany(x => x.Votacoes).HasForeignKey(x => x.ReuniaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.OpcaoMaisVotada).WithMany().HasForeignKey(x => x.ReuniaoVotacaoOpcaoMaisVotadaID);
        }
    }
}