using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Administracao;

namespace Mapping.Logic.Modules.Administracao
{
    public class LogSistemaMap : EntityTypeConfiguration<LogSistema>
    {
        public LogSistemaMap()
        {
            // Primary Key
            this.HasKey(t => t.LogSistemaID);

            // Table & Column Mappings
            this.ToTable("LogSistema");
            
        }
    }
}
