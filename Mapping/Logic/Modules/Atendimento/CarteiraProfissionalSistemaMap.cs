namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.Data.Entity.ModelConfiguration;

    public class CarteiraProfissionalSistemaMap : EntityTypeConfiguration<CarteiraProfissionalSistema>
    {
        public CarteiraProfissionalSistemaMap()
        {
            // Primary Key
            HasKey(t => t.ProcessoID);

            // Properties

            // Table & Column Mappings
            ToTable("CarteiraProfissionalSistema", "dbo");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.DataConfeccao).HasColumnName("DataConfeccao");
            Property(t => t.UsuarioConfeccaoID).HasColumnName("UsuarioConfeccaoID");
            Property(t => t.DataEntrega).HasColumnName("DataEntrega");
            Property(t => t.UsuarioEntregaID).HasColumnName("UsuarioEntregaID");
            Property(t => t.MunicipioInspetoriaID).HasColumnName("MunicipioInspetoriaID");
            Property(t => t.DataEnvioInspetoria).HasColumnName("DataEnvioInspetoria");
            Property(t => t.UsuarioEnvioInspetoriaID).HasColumnName("UsuarioEnvioInspetoriaID");
            Property(t => t.DataDevolucao).HasColumnName("DataDevolucao");
            Property(t => t.UsuarioDevolucaoID).HasColumnName("UsuarioDevolucaoID");

            // Relationships
            HasRequired(t => t.Processo).WithOptional(t => t.CarteiraProfissionalSistema);
            HasRequired(t => t.UsuarioConfeccao).WithMany().HasForeignKey(d => d.UsuarioConfeccaoID);
            HasOptional(t => t.UsuarioEntrega).WithMany().HasForeignKey(d => d.UsuarioEntregaID);
            HasOptional(t => t.MunicipioInspetoria).WithMany().HasForeignKey(x => x.MunicipioInspetoriaID);
            HasOptional(t => t.UsuarioEnvioInspetoria).WithMany().HasForeignKey(x => x.UsuarioEnvioInspetoriaID);
            HasOptional(t => t.UsuarioDevolucao).WithMany().HasForeignKey(x => x.UsuarioDevolucaoID);
        }
    }
}
