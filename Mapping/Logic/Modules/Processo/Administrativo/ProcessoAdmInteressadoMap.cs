namespace Mapping.Logic.Modules.Processo.Administrativo
{
    using Domain.Logic.Entities.Processo.Administrativo;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAdmInteressadoMap : EntityTypeConfiguration<ProcessoAdmInteressado>
    {
        public ProcessoAdmInteressadoMap()
        {
            HasKey(x => x.ProcessoAdmInteressadoID);

            Property(x => x.Email).IsOptional().HasMaxLength(200);
            Property(x => x.Nome).IsRequired().HasMaxLength(200);
            Property(x => x.CpfCnpj).IsRequired().HasMaxLength(14);
            Property(x => x.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAdmInteressado", "dbo");

            HasRequired(x => x.ProcessoAdministrativo).WithMany(x => x.Interessados).HasForeignKey(x => x.ProcessoAdministrativoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Pessoa).WithMany(x => x.ProcessosAdmInteressado).HasForeignKey(x => x.PessoaID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}