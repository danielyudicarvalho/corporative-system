using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.Postagem;

namespace Mapping.Logic.Modules.Cadastro.Postagem
{
    public class RelatorioPostagemMap : EntityTypeConfiguration<RelatorioPostagem>
    {
        public RelatorioPostagemMap()
        {
            // Primary Key
            HasKey(t => t.RelatorioPostagemID);

            // Table & Column Mappings
            ToTable("RelatorioPostagem");

            Property(t => t.RelatorioPostagemID).HasColumnName("RelatorioPostagemID");
            Property(t => t.DataPostagem).HasColumnName("DataPostagem");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.ConvenioCorreios).WithMany().HasForeignKey(x => x.ConvenioCorreiosID);
        }
    }
}
