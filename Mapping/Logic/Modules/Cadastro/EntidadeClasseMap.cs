using System.ComponentModel.DataAnnotations.Schema;

namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;

    public class EntidadeClasseMap : EntityTypeConfiguration<EntidadeClasse>
    {
        public EntidadeClasseMap()
        {
            // Primary Key
            HasKey(t => t.PessoaID);           

            // Table & Column Mappings
            ToTable("EntidadeClasse","dbo");

            Property(t => t.SituacaoEntidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
           

            //Relationships
        }
    }
}
