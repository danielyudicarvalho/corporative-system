namespace Mapping.Logic.Modules.Reuniao.Ata
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Reuniao.Ata;
    public class ReuniaoAtaMap : EntityTypeConfiguration<ReuniaoAta>
    {
        public ReuniaoAtaMap()
        {
            HasKey(x => x.ReuniaoAtaID);

            ToTable("ReuniaoAta", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);


            HasRequired(x => x.Reuniao).WithMany(x => x.Atas).HasForeignKey(x => x.ReuniaoID);

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
