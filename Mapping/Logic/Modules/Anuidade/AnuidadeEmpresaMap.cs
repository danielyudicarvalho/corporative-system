using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Anuidade;

namespace Mapping.Logic.Modules.Anuidade
{
    public class AnuidadeEmpresaMap : EntityTypeConfiguration<AnuidadeEmpresa>
    {
        public AnuidadeEmpresaMap()
        {
            HasKey(t => t.AnuidadeEmpresaID);

            Property(t => t.TipoAnuidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AnuidadeEmpresa");

            HasRequired(x => x.EmpresaSistema).WithMany(x => x.AnuidadesEmpresa).HasForeignKey(x => x.EmpresaSistemaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.FaixaCriterioCobranca).WithMany().HasForeignKey(x => x.FaixaCriterioCobrancaID);
            HasRequired(x => x.Titulo).WithMany(t => t.AnuidadesEmpresa).HasForeignKey(x => x.TituloID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}