namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class EmpresaSistemaMap : EntityTypeConfiguration<EmpresaSistema>
    {
        public EmpresaSistemaMap()
        {
            HasKey(t => t.PessoaID);

            Property(t => t.NumeroRegistro).IsOptional().HasMaxLength(20);
            Property(t => t.NumeroVisto).IsOptional().HasMaxLength(20);
            Property(t => t.UFRegistroOrigemID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoEmpresaSistemaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.MotivoSituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoEmpresaSistemaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("EmpresaSistema", "dbo");

            HasOptional(t => t.UsuarioAtualizacaoEmpresa).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoEmpresaID);
        }
    }
}