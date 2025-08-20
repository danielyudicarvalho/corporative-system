namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro.PJ;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ComponenteEmpresaMap : EntityTypeConfiguration<ComponenteEmpresa>
    {
        public ComponenteEmpresaMap()
        {
            HasKey(t => t.ComponenteEmpresaID);

            Property(t => t.Nome).HasMaxLength(200);
            Property(t => t.CpfCnpj).HasMaxLength(14);
            Property(t => t.Formacao).HasMaxLength(100);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ComponenteEmpresa", "dbo");

            HasRequired(x => x.PessoaJuridica).WithMany(x => x.Componentes).HasForeignKey(x => x.PessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(x => x.ProfissionalSistema).WithMany().HasForeignKey(x => x.ProfissionalSistemaID);
            HasOptional(x => x.EmpresaSistema).WithMany().HasForeignKey(x => x.EmpresaSistemaID);
            HasOptional(x => x.ComponenteSubstituido).WithMany().HasForeignKey(t => t.ComponenteSubstituidoID);

            Ignore(x => x.NomeComponente);
        }
    }
}