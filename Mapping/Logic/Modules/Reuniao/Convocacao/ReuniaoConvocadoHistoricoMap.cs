namespace Mapping.Logic.Modules.Reuniao.Convocacao
{
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using System.Data.Entity.ModelConfiguration;
    public class ReuniaoConvocadoHistoricoMap : EntityTypeConfiguration<ReuniaoConvocadoHistorico>
    {
        public ReuniaoConvocadoHistoricoMap()
        {
            HasKey(x => x.ReuniaoConvocadoHistoricoID);

            ToTable("ReuniaoConvocadoHistorico", "dbo");

            HasRequired(x => x.Convocado).WithMany(t => t.Historicos).HasForeignKey(x => x.ReuniaoConvocadoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioEnvio).WithMany().HasForeignKey(x => x.UsuarioEnvioID);
            HasOptional(x => x.SumarioAnexo).WithMany().HasForeignKey(x => x.SumarioAnexoID);
            HasOptional(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
        }
    }
}