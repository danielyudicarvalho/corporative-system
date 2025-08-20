namespace Mapping.Logic.Modules.Reuniao.Votacao
{
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class ReuniaoVotacaoParticipanteMap : EntityTypeConfiguration<ReuniaoVotacaoParticipante>
    {
        public ReuniaoVotacaoParticipanteMap()
        {
            HasKey(x => x.ReuniaoVotacaoParticipanteID);

            Property(x => x.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.VotoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReuniaoVotacaoParticipante", "dbo");

            HasRequired(x => x.Votacao).WithMany(x => x.ParticipantesVotacao).HasForeignKey(x => x.ReuniaoVotacaoID);
            HasRequired(x => x.Participante).WithMany(x => x.Votacoes).HasForeignKey(x => x.ReuniaoParticipanteID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(t => t.OpcaoVoto).WithMany(t => t.Participantes).HasForeignKey(t => t.ReuniaoVotacaoOpcaoID);
        }
    }
}