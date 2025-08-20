using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.Correios;

namespace Mapping.Logic.Modules.Cadastro.Correios
{
    public class MotivoDevolucaoARMap :  EntityTypeConfiguration<MotivoDevolucaoAR>
    {
        public MotivoDevolucaoARMap()
        {
            // Primary Key
            HasKey(t => t.MotivoDevolucaoARID);

            // Properties
            Property(t => t.Descricao).IsRequired().HasMaxLength(156);

            // Table & Column Mappings
            ToTable("MotivoDevolucaoAR", "dbo");
        }
    }
}
