using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.Noticia;

namespace Mapping.Logic.Modules.Cadastro.Noticia
{
    public class NoticiaLidaMap : EntityTypeConfiguration<NoticiaLida>
    {
        public NoticiaLidaMap()
        {
            HasKey(t => new { t.NoticiaID, t.UsuarioLeituraID});

            // Table & Column Mappings
            ToTable("NoticiaLida");

            Property(t => t.UsuarioLeituraID).HasColumnName("UsuarioLeituraID");
            Property(t => t.NoticiaID).HasColumnName("NoticiaID");
            Property(t => t.DataLeitura).HasColumnName("DataLeitura");

            HasRequired(x => x.UsuarioLeitura).WithMany().HasForeignKey(x => x.UsuarioLeituraID);
            HasRequired(x => x.Noticia).WithMany(t=>t.Leituras).HasForeignKey(x => x.NoticiaID);
        }
    }
}
