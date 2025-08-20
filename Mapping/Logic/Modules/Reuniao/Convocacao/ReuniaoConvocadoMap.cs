namespace Mapping.Logic.Modules.Reuniao.Convocacao
{
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReuniaoConvocadoMap : EntityTypeConfiguration<ReuniaoConvocado>
    {
        public ReuniaoConvocadoMap()
        {
            HasKey(x => x.ReuniaoConvocadoID);

            ToTable("ReuniaoConvocado", "dbo");

            Property(x => x.Nome).IsRequired().HasMaxLength(200);
            Property(x => x.Email).IsRequired().HasMaxLength(200);
            Property(x => x.Descricao).IsOptional().HasMaxLength(250);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Convocacao).WithMany(t => t.Convocados).HasForeignKey(x => x.ReuniaoConvocacaoID);
            HasRequired(x => x.ConvocadoEfetivo).WithMany().HasForeignKey(x => x.ReuniaoConvocadoEfetivoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Cargo).WithMany().HasForeignKey(x => x.CargoID);
            HasOptional(x => x.PessoaFisica).WithMany().HasForeignKey(x => x.PessoaFisicaID);
            HasOptional(x => x.UsuarioEnvio).WithMany().HasForeignKey(x => x.UsuarioEnvioID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
            HasOptional(x => x.SumarioAnexo).WithMany().HasForeignKey(x => x.SumarioAnexoID);

            Ignore(x => x.Conselheiro);
            Ignore(x => x.Integrante);
        }
    }
}