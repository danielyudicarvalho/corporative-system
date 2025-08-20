namespace Mapping.Logic.Modules.Reuniao.Votacao
{
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReuniaoVotacaoOpcaoMap : EntityTypeConfiguration<ReuniaoVotacaoOpcao>
    {
        public ReuniaoVotacaoOpcaoMap()
        {
            HasKey(x => x.ReuniaoVotacaoOpcaoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReuniaoVotacaoOpcao", "dbo");

            HasRequired(x => x.Votacao).WithMany(x => x.Opcoes).HasForeignKey(x => x.ReuniaoVotacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}