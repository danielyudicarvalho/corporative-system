namespace Mapping.Logic.Modules.Reuniao.Pauta
{
    using Domain.Logic.Entities.Reuniao.Pauta;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReuniaoPautaMap : EntityTypeConfiguration<ReuniaoPauta>
    {
        public ReuniaoPautaMap()
        {
            HasKey(x => x.ReuniaoPautaID);

            ToTable("ReuniaoPauta", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Agenda).WithMany(t => t.Pautas).HasForeignKey(x => x.AgendaReuniaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.ConvocacaoValida).WithMany().HasForeignKey(x => x.ReuniaoConvocacaoValidaID);
            HasOptional(x => x.ReuniaoValida).WithMany().HasForeignKey(x => x.ReuniaoValidaID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}