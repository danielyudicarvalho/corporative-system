namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.Data.Entity.ModelConfiguration;

    public class PerfilMetodoMap : EntityTypeConfiguration<PerfilMetodo>
    {
        public PerfilMetodoMap()
        {
            HasKey(t => new { t.PerfilID, t.MetodoID });

            ToTable("PerfilMetodo", "dbo");

            HasRequired(t => t.Perfil).WithMany(t => t.Metodos).HasForeignKey(t => t.PerfilID);
            HasRequired(t => t.Metodo).WithMany(t => t.Perfils).HasForeignKey(t => t.MetodoID);
        }
    }
}