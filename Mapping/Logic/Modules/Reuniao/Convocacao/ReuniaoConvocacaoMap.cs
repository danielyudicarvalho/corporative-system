namespace Mapping.Logic.Modules.Reuniao.Convocacao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    public class ReuniaoConvocacaoMap : EntityTypeConfiguration<ReuniaoConvocacao>
    {
        public ReuniaoConvocacaoMap()
        {
            HasKey(x => x.ReuniaoConvocacaoID);

            ToTable("ReuniaoConvocacao", "dbo");

            Property(x => x.Texto).IsMaxLength().IsRequired();
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Pauta).WithMany(t => t.Convocacoes).HasForeignKey(x => x.ReuniaoPautaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.ConvocacaoSubstituida).WithMany().HasForeignKey(x => x.ReuniaoConvocacaoSubstituidaID);
            HasOptional(x => x.UsuarioEnvio).WithMany().HasForeignKey(x => x.UsuarioEnvioID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}