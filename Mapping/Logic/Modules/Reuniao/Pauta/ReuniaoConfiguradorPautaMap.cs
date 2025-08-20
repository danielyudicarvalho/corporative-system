namespace Mapping.Logic.Modules.Reuniao.Pauta
{
    using Domain.Logic.Entities.Reuniao.Pauta;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReuniaoConfiguradorPautaMap : EntityTypeConfiguration<ReuniaoConfiguradorPauta>
    {
        public ReuniaoConfiguradorPautaMap()
        {
            HasKey(x => x.ReuniaoConfiguradorPautaID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TipoVotacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.FinalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReuniaoConfiguradorPauta", "dbo");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.ConfiguradorPai).WithMany(t => t.ItensFilhos).HasForeignKey(x => x.ReuniaoConfiguradorPautaPaiID);
        }
    }
}