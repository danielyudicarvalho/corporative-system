namespace Mapping.Logic.Modules.Eleicao
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Eleicao;
    using System.ComponentModel.DataAnnotations.Schema;
    public class OpcaoLocalVotacaoMap : EntityTypeConfiguration<OpcaoLocalVotacao>
    {
        public OpcaoLocalVotacaoMap()
        {
            HasKey(x => x.OpcaoLocalVotacaoID);

            ToTable("OpcaoLocalVotacao", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.LocalVotacao).WithMany(x => x.Opcoes).HasForeignKey(x => x.LocalVotacaoID);
            HasRequired(x => x.ProfissionalSistema).WithMany(x => x.OpcoesLocalVotacao)
                .HasForeignKey(x => x.ProfissionalSistemaID);
            
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.Protocolo).WithMany().HasForeignKey(x => x.ProtocoloID);

        }
    }
}
