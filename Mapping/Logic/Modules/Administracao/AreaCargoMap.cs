namespace Mapping.Logic.Modules.Administracao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Administracao;
    public class AreaCargoMap : EntityTypeConfiguration<AreaCargo>
    {
        public AreaCargoMap()
        {
            ToTable("AreaCargo", "dbo");

            HasKey(x => x.AreaCargoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            Ignore(x => x.CargoPaiID);

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasRequired(t => t.Area).WithMany(t => t.Cargos).HasForeignKey(d => d.AreaID);
            HasRequired(t => t.Cargo).WithMany(t => t.Areas).HasForeignKey(d => d.CargoID);
            HasOptional(t => t.AreaCargoPai).WithMany(t => t.Filhos).HasForeignKey(d => d.AreaCargoPaiID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
        }
    }
}
