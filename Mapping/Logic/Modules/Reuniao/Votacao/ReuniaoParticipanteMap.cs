namespace Mapping.Logic.Modules.Reuniao.Votacao
{
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReuniaoParticipanteMap : EntityTypeConfiguration<ReuniaoParticipante>
    {
        public ReuniaoParticipanteMap()
        {
            HasKey(t => t.ReuniaoParticipanteID);

            Property(t => t.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoQuorumValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReuniaoParticipante", "dbo");

            HasRequired(t => t.Reuniao).WithMany(t => t.Participantes).HasForeignKey(t => t.ReuniaoID);
            HasOptional(t => t.Efetivo).WithMany().HasForeignKey(t => t.ReuniaoParticipanteEfetivoID);
            HasOptional(t => t.Conselheiro).WithMany().HasForeignKey(t => t.ProfissionalSistemaConselheiroID);
            HasOptional(t => t.PessoaArea).WithMany().HasForeignKey(t => t.PessoaAreaID);
            HasOptional(t => t.Convocado).WithMany(t => t.Participantes).HasForeignKey(t => t.ReuniaoConvocadoID);
            HasRequired(t => t.Usuario).WithMany().HasForeignKey(t => t.UsuarioID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}