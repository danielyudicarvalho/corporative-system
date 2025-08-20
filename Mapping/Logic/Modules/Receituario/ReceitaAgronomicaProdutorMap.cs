using Domain.Logic.Entities.Receituario;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    public class ReceitaAgronomicaProdutorMap : EntityTypeConfiguration<ReceitaAgronomicaProdutor>
    {
        public ReceitaAgronomicaProdutorMap()
        {
            HasKey(t => t.ReceitaAgronomicaID);

            // Properties       
            Property(t => t.Nome).IsRequired();
            Property(t => t.CpfCnpj).IsRequired();
            Property(t => t.Localizacao).HasMaxLength(200);            
            Property(t => t.MunicipioID).IsRequired();
            Property(t => t.InscricaoEstadual).HasMaxLength(9);

            // Table & Column Mappings
            ToTable("ReceitaAgronomicaProdutor");

            Property(t => t.ReceitaAgronomicaID).HasColumnName("ReceitaAgronomicaID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.CpfCnpj).HasColumnName("CpfCnpj");
            Property(t => t.Localizacao).HasColumnName("Localizacao");
            Property(t => t.MunicipioID).HasColumnName("MunicipioID");
            Property(t => t.InscricaoEstadual).HasColumnName("InscricaoEstadual");

            HasRequired(x => x.Municipio).WithMany().HasForeignKey(x => x.MunicipioID);
           

        }
    }
}
